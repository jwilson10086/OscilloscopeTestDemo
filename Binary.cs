using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Binary : Form
    {
        private TcpClient client;
        private NetworkStream stream;
        private string ip;
        private const int port = 5025;

        private string channel = "CHAN1";
        private double probe = 1.0;

        private const string SaveDirectory = @"D:\OscilloscopeData";
        private const string Filename = "scope";
        private bool stopRequested = false;

        // 用于手动设置时间和点数
        private double timeSet = 3.0;
        private int points = 50000;

        public Binary()
        {
            InitializeComponent();
        }

        private enum LogType { Info, Send, Recv, Error }

        private void Log(string msg, LogType type = LogType.Info)
        {
            string prefix = "";
            if (type == LogType.Send) prefix = "SEND -> ";
            else if (type == LogType.Recv) prefix = "RECV <- ";
            else if (type == LogType.Error) prefix = "ERROR !! ";

            string text = $"[{DateTime.Now:HH:mm:ss.fff}] {prefix}{msg}\r\n";

            if (txtData.InvokeRequired)
            {
                txtData.Invoke(new Action(() =>
                {
                    txtData.AppendText(text);
                    txtData.SelectionStart = txtData.Text.Length;
                    txtData.ScrollToCaret();
                }));
            }
            else
            {
                txtData.AppendText(text);
                txtData.SelectionStart = txtData.Text.Length;
                txtData.ScrollToCaret();
            }
        }

        public class WavePoint
        {
            public DateTime Time { get; set; }
            public double Current { get; set; }
        }

        private void Connect()
        {
            if (client != null && client.Connected) return;
            try
            {
                ip = txb_address.Text.Trim();
                client = new TcpClient();
                client.ReceiveTimeout = 30000;
                client.SendTimeout = 10000;
                client.Connect(ip, port);
                stream = client.GetStream();

                string idn = Query("*IDN?");
                Log("连接成功");
                Log(idn);
            }
            catch (Exception ex)
            {
                Log(ex.Message, LogType.Error);
            }
        }

        private void Write(string cmd)
        {
            Log(cmd, LogType.Send);
            byte[] buf = Encoding.ASCII.GetBytes(cmd + "\n");
            stream.Write(buf, 0, buf.Length);
        }

        private string Query(string cmd)
        {
            Write(cmd);
            string result = ReadLine();
            Log(result, LogType.Recv);
            return result;
        }

        private string ReadLine()
        {
            List<byte> data = new List<byte>();

            while (true)
            {
                int b = stream.ReadByte();

                if (b == -1)
                    throw new IOException("连接断开");

                // SCPI结束符
                if (b == '\n')
                    break;

                // 过滤 \r
                if (b != '\r')
                    data.Add((byte)b);
            }

            return Encoding.ASCII.GetString(data.ToArray()).Trim();
        }

        // ====================== Binary 数据读取 ======================
        private byte[] ReadBinaryBlock()
        {
            try
            {
                // 1. 读取头部 '#'
                int hash = stream.ReadByte();
                if (hash != '#')
                    throw new Exception("Binary头部不是 #");

                // 2. 读取长度位数
                int lenDigits = stream.ReadByte() - '0';
                byte[] lenBuf = new byte[lenDigits];
                stream.Read(lenBuf, 0, lenDigits);
                string lenStr = Encoding.ASCII.GetString(lenBuf);
                int dataLen = int.Parse(lenStr);

                Log("Binary数据长度 = " + dataLen + " 字节");

                // 3. 读取实际数据（加强循环）
                byte[] data = new byte[dataLen];
                int total = 0;
                int retry = 0;

                while (total < dataLen && retry < 50)   // 增加重试机制
                {
                    int read = stream.Read(data, total, dataLen - total);
                    if (read > 0)
                    {
                        total += read;
                        retry = 0;
                    }
                    else
                    {
                        retry++;
                        Thread.Sleep(20);   // 短暂等待
                    }
                }

                Log("实际接收字节 = " + total + " / " + dataLen);

                if (total < dataLen)
                    Log("警告：数据未读完整！", LogType.Error);

                // 读取Binary结束后的 \n
                stream.ReadByte();

                return data;
            }
            catch (Exception ex)
            {
                Log("Binary读取失败: " + ex.Message, LogType.Error);
                return null;
            }
        }

        // ====================== 配置示波器 ======================
        private void ConfigScope(double totalTimeSec, int points)
        {
            Write(":STOP");
            Thread.Sleep(500);

            Write(":" + channel + ":DISP ON");
            Write(":" + channel + ":COUP DC");
            Write(":" + channel + ":UNIT V");
            Write(":" + channel + ":PROB " + probe.ToString());
            Write(":" + channel + ":SCAL 0.001");

            double timeScale = totalTimeSec / 10.0;
            Write(":TIM:SCAL " + timeScale.ToString(CultureInfo.InvariantCulture));

            Write(":ACQ:TYPE NORM");
            Write(":ACQ:POIN " + points);
            Write(":WAV:POIN " + points);
            Write(":WAV:POIN:MODE RAW");
            Write(":WAV:FORM WORD");
            Write(":WAV:BYT LSBF");
        }

        // ====================== 读取波形 ======================
        private List<WavePoint> ReadWaveform()
        {
            List<WavePoint> list = new List<WavePoint>();

            Write(":WAV:SOUR " + channel);
            Write(":WAV:POIN:MODE RAW");
            Write(":WAV:FORM WORD");
            Write(":WAV:BYT LSBF");

            string acq = Query(":ACQ:POIN?");
            string wav = Query(":WAV:POIN?");
            Log("ACQ:POIN = " + acq);
            Log("WAV:POIN = " + wav);

            string xinc_str = Query(":WAV:XINC?");
            string yinc_str = Query(":WAV:YINC?");
            string yor_str = Query(":WAV:YOR?");
            string yref_str = Query(":WAV:YREF?");

            double xinc = double.Parse(xinc_str, CultureInfo.InvariantCulture);
            double yinc = double.Parse(yinc_str, CultureInfo.InvariantCulture);
            double yor = double.Parse(yor_str, CultureInfo.InvariantCulture);
            double yref = double.Parse(yref_str, CultureInfo.InvariantCulture);

            Log("XINC = " + xinc.ToString());
            Log("YINC = " + yinc.ToString());
            Log("YOR  = " + yor.ToString());
            Log("YREF = " + yref.ToString());

            Write(":WAV:DATA?");
            byte[] raw = ReadBinaryBlock();
            if (raw == null || raw.Length == 0) return list;

            int count = raw.Length / 2;
            Log("实际读取点数 = " + count.ToString());

            DateTime start = DateTime.Now;
            double maxC = double.MinValue, minC = double.MaxValue;

            for (int i = 0; i < count; i++)
            {
                ushort adc = BitConverter.ToUInt16(raw, i * 2);

                double voltage = 0;

                // ==================== 请依次尝试下面4种公式 ====================
                // 公式1（当前最推荐）
                voltage = (adc - yref) * yinc + yor;

                // 公式2（去掉YOR）
                // voltage = (adc - yref) * yinc;

                // 公式3（Keysight经典公式）
                // voltage = adc * yinc + yor;

                // 公式4（最简版，只用YINC）
                // voltage = (adc - 32768) * yinc;

                double current_ma = voltage * 1000 ;     // 0.1V/A 探头

                if (current_ma > maxC) maxC = current_ma;
                if (current_ma < minC) minC = current_ma;

                list.Add(new WavePoint
                {
                    Time = start.AddSeconds(i * xinc),
                    Current = current_ma
                });
            }

            Log("程序读取 - 最大电流: " + maxC.ToString("F3") + " mA");
            Log("程序读取 - 最小电流: " + minC.ToString("F3") + " mA");

            return list;
        }

        private void SaveCsv(List<WavePoint> data)
        {
            Directory.CreateDirectory(SaveDirectory);
            string file = Path.Combine(SaveDirectory, Filename + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".csv");

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Time,Current(mA)");
            foreach (var p in data)
            {
                sb.AppendLine(p.Time.ToString("HH:mm:ss.ffff") + "," + p.Current.ToString("F6"));
            }
            File.WriteAllText(file, sb.ToString(), Encoding.UTF8);
            Log("CSV保存成功: " + file);
        }

        public void TimeTrigger(double durationSec, int points)
        {
            stopRequested = false;
            new Thread(() =>
            {
                try
                {
                    Connect();
                    ConfigScope(durationSec, points);

                    Write(":SINGLE");
                    Log("开始单次采集...");

                    Thread.Sleep((int)(durationSec * 1000 + 2500));

                    if (!stopRequested)
                    {
                        var data = ReadWaveform();
                        SaveCsv(data);
                        Log("最终采集点数 = " + data.Count);
                    }
                }
                catch (Exception ex)
                {
                    Log("错误: " + ex.Message, LogType.Error);
                }
            })
            { IsBackground = true }.Start();
        }

        private void btnConnect_Click(object sender, EventArgs e) => Connect();

        // ====================== 设置按钮 ======================
        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                timeSet = Convert.ToDouble(textBox1.Text);
                points = Convert.ToInt32(textBox2.Text);
                Log("设置成功 → 时间: " + timeSet + " 秒, 点数: " + points);
            }
            catch (Exception ex)
            {
                Log("设置失败: " + ex.Message, LogType.Error);
            }
        }

        // ====================== 开始采集按钮 ======================
        private void btnStartTime_Click(object sender, EventArgs e)
        {
            TimeTrigger(timeSet, points);
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            stopRequested = true;
            Write(":STOP");
            Log("用户停止采集");
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            try { stream?.Close(); client?.Close(); } catch { }
            base.OnFormClosing(e);
        }
    }
}