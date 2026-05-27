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
    public partial class Ascii : Form
    {
        private TcpClient client;
        private NetworkStream stream;
        private string ip;
        private double timeSet;
        private int points;
        private const int port = 5025;

        private string channel = "CHAN1";
        private double probe = 10.0;

        private const string SaveDirectory = @"D:\OscilloscopeData";
        private const string Filename = "scope";
        private bool stopRequested = false;

        public Ascii()
        {
            InitializeComponent();
        }

        private enum LogType
        {
            Info,
            Send,
            Recv,
            Error
        }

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
            byte[] buf = new byte[16384];
            int len = stream.Read(buf, 0, buf.Length);
            return Encoding.ASCII.GetString(buf, 0, len).Trim();
        }


        // ====================== 改进后的可靠读取（推荐替换） ======================
        // ====================== 更稳定的 ReadBig（推荐替换） ======================
        private string ReadBig()
        {
            try
            {
                byte[] buf = new byte[4 * 1024 * 1024]; // 加大到4MB
                StringBuilder sb = new StringBuilder(3000000);
                int totalRead = 0;
                int readCount = 0;

                Log("开始读取ASCII波形数据... (请等待)");

                Thread.Sleep(500); // 给示波器更多准备时间

                DateTime startTime = DateTime.Now;
                DateTime timeout = startTime.AddSeconds(20); // 最长等待20秒

                while (DateTime.Now < timeout)
                {
                    if (stream.DataAvailable)
                    {
                        readCount = stream.Read(buf, 0, buf.Length);
                        if (readCount > 0)
                        {
                            sb.Append(Encoding.ASCII.GetString(buf, 0, readCount));
                            totalRead += readCount;
                        }
                    }
                    else
                    {
                        Thread.Sleep(30);
                    }

                    // 如果已经读到足够多数据，且后面没数据了，就退出
                    if (totalRead > 100000 && readCount < 512)
                    {
                        Thread.Sleep(300);
                        break;
                    }
                }

                Log("ASCII数据总长度 = " + totalRead.ToString() + " 字节");
                return sb.ToString();
            }
            catch (Exception ex)
            {
                Log("ReadBig 失败: " + ex.Message, LogType.Error);
                return "";
            }
        }

        private void ConfigScope(double totalTimeSec, int points)
        {
            // 停止当前采集
            Write(":STOP");
            Thread.Sleep(500);

            // 通道显示打开
            Write(":" + channel + ":DISP ON");

            // 通道耦合方式设为 DC（直流耦合）
            Write(":" + channel + ":COUP DC");

            // 通道单位设为 V（电压）
            Write(":" + channel + ":UNIT V");

            // 探头倍率设置（你当前是10倍探头）
            Write(":" + channel + ":PROB " + probe.ToString());

            // 垂直档位设置（0.1 = 100mV/div），影响波形在屏幕上的幅度
            Write(":" + channel + ":SCAL 0.1");

            // 时间轴设置：总时间 / 10 = 每格的时间
            // 例如采集3秒，则每格0.3秒（总共10格）
            double timeScale = totalTimeSec / 10.0;
            Write(":TIM:SCAL " + timeScale.ToString(CultureInfo.InvariantCulture));

            // 采集模式设为普通模式（NORM）
            Write(":ACQ:TYPE NORM");

            // 设置波形数据格式为 ASCII（方便程序读取，但点数受限制）
            Write(":WAV:FORM ASC");

            // 波形读取模式设为 RAW（原始数据，不做插值）
            Write(":WAV:POIN:MODE RAW");

            // 设置硬件实际采集的点数（希望采集多少点）
            Write(":ACQ:POIN " + points.ToString());
        }

        private List<WavePoint> ReadWaveform()
        {
            List<WavePoint> list = new List<WavePoint>();

            Write(":WAV:SOUR " + channel);
            //Write(":WAV:POIN:MODE RAW");
            //Write(":WAV:FORM ASC");

            // 查询实际设置的点数
            string actualPoints = Query(":WAV:POIN?");
            Log("示波器实际点数设置 = " + actualPoints);

            string xinc_str = Query(":WAV:XINC?");
            double xinc = double.Parse(xinc_str, CultureInfo.InvariantCulture);
            Log("XINC = " + xinc.ToString());

            Write(":WAV:DATA?");
            string raw = ReadBig();

            string payload = raw.Trim();

            string[] arr = payload.Split(
                new[] { ',' },
                StringSplitOptions.RemoveEmptyEntries);

            Log("实际读取点数 = " + arr.Length.ToString());

            DateTime start = DateTime.Now;
            double maxCurrent = double.MinValue;
            double minCurrent = double.MaxValue;

            for (int i = 0; i < arr.Length; i++)
            {
                if (double.TryParse(arr[i].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out double v))
                {
                    // 当前探头 0.1V/A → 电压转 mA
                    double current_ma = v * 1000;

                    if (current_ma > maxCurrent) maxCurrent = current_ma;
                    if (current_ma < minCurrent) minCurrent = current_ma;

                    list.Add(new WavePoint
                    {
                        Time = start.AddSeconds(i * xinc),
                        Current = current_ma
                    });
                }
            }

            Log("程序读取 - 最大电流: " + maxCurrent.ToString("F3") + " mA");
            Log("程序读取 - 最小电流: " + minCurrent.ToString("F3") + " mA");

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

                    Write(":ACQuire:MANual 1");
                    Write(":SINGLE");
                    Log("开始单次采集...");

                    Thread.Sleep((int)(durationSec * 1000 + 3000));

                    if (!stopRequested)
                    {
                        var data = ReadWaveform();
                        SaveCsv(data);
                        Log("最终采集点数 = " + data.Count.ToString());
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
        private void btnStartTime_Click(object sender, EventArgs e) => TimeTrigger(timeSet, points); // 先用5万点测试稳定性
        private void btnStop_Click(object sender, EventArgs e)
        {
            stopRequested = true;
            Write(":STOP");
            Log("用户停止采集");
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            try
            {
                if (stream != null) stream.Close();
                if (client != null) client.Close();
            }
            catch { }
            base.OnFormClosing(e);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            timeSet = Convert.ToDouble(textBox1.Text);
            points = Convert.ToInt32(textBox2.Text);
            Log("示波器时间设置 = " + timeSet);
            Log("示波器点位设置 = " + points);
        }
    }
}