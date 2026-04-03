using System;
using System.IO;
using System.IO.Ports;
using System.Collections.Generic;
using System.Threading;

class MultiSerial
{
    static int START_VALUE, END_VALUE, ERROR_VALUE, THRESHOLD, N, INTERVAL;
    static int RANDOM_VALUE;
    static int BAUDRATE;
    static string COMPORT;

    static Random rand = new Random();

    static void LoadConfig(string file)
    {
        Dictionary<string, string> cfg = new Dictionary<string, string>();

        foreach (string line in File.ReadAllLines(file))
        {
            if (line.Contains("="))
            {
                string[] p = line.Split(new char[] { '=' }, 2);
                cfg[p[0].Trim()] = p[1].Trim();
            }
        }

        COMPORT = cfg["COMPORT"];
        BAUDRATE = int.Parse(cfg["BAUDRATE"]);
        START_VALUE = int.Parse(cfg["START_VALUE"]);
        END_VALUE = int.Parse(cfg["END_VALUE"]);
        ERROR_VALUE = int.Parse(cfg["ERROR_VALUE"]);
        THRESHOLD = int.Parse(cfg["THRESHOLD"]);
        N = int.Parse(cfg["N"]);
        INTERVAL = int.Parse(cfg["INTERVAL_MS"]);
        RANDOM_VALUE = int.Parse(cfg["RANDOM_VALUE"]);
    }

    static int GenerateValue()
    {
        if (RANDOM_VALUE == 1 && rand.Next(20) == 0)
            return ERROR_VALUE;

        int v = rand.Next(START_VALUE, END_VALUE + 1);

        if (v > THRESHOLD)
            return THRESHOLD + 1;

        return v;
    }

    static void Main(string[] args)
    {
        string cfgFile = args.Length > 0 ? args[0] : "device.txt";

        if (!File.Exists(cfgFile))
        {
            Console.WriteLine("Config file not found: " + cfgFile);
            return;
        }

        LoadConfig(cfgFile);

        SerialPort port = new SerialPort(
            COMPORT,
            BAUDRATE,
            Parity.None,
            8,
            StopBits.One
        );

        port.NewLine = "\r\n";
        port.Open();

        Console.WriteLine("Streaming on " + COMPORT + " using " + cfgFile);

        while (true)
        {
            for (int i = 1; i <= N; i++)
            {
                int v = GenerateValue();
                string msg;

                if (v == ERROR_VALUE)
                    msg = "VALUE" + i + "=ERROR";
                else
                    msg = "VALUE" + i + "=" + v;

                port.WriteLine(msg);
                Thread.Sleep(50);
            }

            Thread.Sleep(INTERVAL);
        }
    }
}
