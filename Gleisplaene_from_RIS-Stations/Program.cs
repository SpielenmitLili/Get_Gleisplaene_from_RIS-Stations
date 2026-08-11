//
//  _     _ _ _               _
// | |   (_) (_)___ _   _ ___| |_ ___ _ __ ___
// | |   | | | / __| | | / __| __/ _ \ '_ ` _ \
// | |___| | | \__ \ |_| \__ \ ||  __/ | | | | |
// |_____|_|_|_|___/\__, |___/\__\___|_| |_| |_|
//                  |___/
//
// This program was created with ❤️ by Lili Urban in Limburg(Lahn)
// Contact: info@lili-urban.net
//
//

// Lädt mit einem vorhandenen Export von RIS-Stations die Gleispläne von Stationen herunter und speichert sie in einem Ordner ab.

using Gleisplaene_from_RIS_Stations.Classes;
using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Reflection.Emit;
using System.Security.Principal;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Gleisplaene_from_RIS_Stations
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            string currentTime = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss");
            string userName = Environment.UserName;
            string machineName = Environment.MachineName;
            string processName = Process.GetCurrentProcess().ProcessName;

            Console.WriteLine("#############################################################################");
            Console.WriteLine(currentTime + " | Process started for user " + userName + " on " + machineName + " in program " + processName);
            Console.WriteLine(currentTime + " | " + processName + " by Lili Urban started!");
            Console.WriteLine("#############################################################################");
            Console.WriteLine(" ");
            Console.WriteLine(" ");
            Console.WriteLine(" ");

            try
            {
                await StartDownload(args);
            }
            catch (Exception error)
            {
                ErrorHandler(error, machineName, userName, processName);
            }

            currentTime = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss");

            currentTime = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss");

            Console.WriteLine(" ");
            Console.WriteLine(" ");
            Console.WriteLine(" ");
            Console.WriteLine("#############################################################################");
            Console.WriteLine(currentTime + " | Process completed for user " + userName + " on " + machineName + " in program " + processName);
            Console.WriteLine(currentTime + " | " + processName + " by Lili Urban ended!");
            Console.WriteLine("#############################################################################");
            Console.WriteLine(" ");
            Console.WriteLine(" ");
            Console.WriteLine(" ");
        }

        static async Task StartDownload(string[] args)
        {
            if (args.Length < 0)
            {
                throw new Exception("Kein Pfad zur ris-stations-JSON angegeben!");
            }

            if (!File.Exists(args[0]))
            {
                throw new Exception("Die angegebene Datei existiert nicht!");
            }

            string json = File.ReadAllText(args[0]);
            RisStations[] stations = JsonConvert.DeserializeObject<RisStations[]>(json);

            ArrayList alreadyDownloaded = new ArrayList();
            int successfullDownload = 0;
            int errorDownload = 0;
            int skippedDownload = 0;

            int totalStations = stations.Length;
            int currentStation = 0;

            Console.WriteLine("Insgesamt wurden " + totalStations + " Betriebsstellen gefunden!");
            Console.WriteLine("Download von Gleisplänen beginnt nun...");

            foreach (RisStations station in stations)
            {
                string stationName = "Teststation Hbf";
                string RIL100 = "TESTCODE";

                stationName = station.names?.de?.nameLong ?? "";
                RIL100 = station.keys?.rl100 ?? "";

                currentStation++;

                double percent = (double)currentStation / totalStations * 100;
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine($"[{currentStation}/{totalStations}] ({percent:F2}%) {stationName}");
                Console.ResetColor();

                if (string.IsNullOrEmpty(RIL100))
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("[SKIP] | Betriebsstelle " + stationName + "hat kein RIL-Code!");
                    Console.ResetColor();
                    skippedDownload++;
                    continue;
                }
                else
                {
                    int result = await DownloadGleisplan(RIL100, stationName, alreadyDownloaded);

                    if (result == 1)
                    {
                        alreadyDownloaded.Add(RIL100);
                        successfullDownload++;
                    }
                    else if (result == 0)
                    {
                        errorDownload++;
                    }
                    else if (result == 2)
                    {
                        skippedDownload++;
                    }
                }
            }

            Console.WriteLine(" ");
            Console.WriteLine(" ");
            Console.WriteLine(" ");

            Console.WriteLine("#############################################################################");
            Console.WriteLine("Ergebnisse des Downloads");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Erfolgreich heruntergeladen: " + successfullDownload.ToString());
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Nicht gefunden: " + errorDownload.ToString());
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Übersprungen: " + skippedDownload.ToString());
            Console.ResetColor();
            Console.WriteLine("#############################################################################");
        }

        static async Task<int> DownloadGleisplan(string RIL100, string betriebsstelle, ArrayList alreadyDownloaded)
        {
            string url = $"https://trassenfinder.de/api/web/dokumente/{RIL100}_APN-Skizze.pdf";
            string downloadFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "downloaded");
            string outFile = Path.Combine(downloadFolder, $"{RIL100}_APN-Skizze.pdf");

            Directory.CreateDirectory(downloadFolder);

            if (!alreadyDownloaded.Contains(RIL100))
            {
                using (HttpClient client = new HttpClient())
                {
                    HttpResponseMessage response = await client.GetAsync(url);

                    if (response.IsSuccessStatusCode)
                    {
                        byte[] pdfData = await response.Content.ReadAsByteArrayAsync();
                        await File.WriteAllBytesAsync(outFile, pdfData);
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine($"[OK] | {betriebsstelle} ({RIL100}) heruntergeladen");
                        Console.ResetColor();
                        Thread.Sleep(100);
                        return 1;
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine($"[ERROR] | {betriebsstelle} ({RIL100}) nicht gefunden");
                        Console.ResetColor();
                        Thread.Sleep(100);
                        return 0;
                    }
                }
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"[SKIP] | {betriebsstelle} ({RIL100}) bereits heruntergeladen");
                Console.ResetColor();
                return 2;
            }
        }

        static void ErrorHandler(Exception error, string machineName, string userName, string processName)
        {
            string currentTime = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss");

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(" ");
            Console.WriteLine(" ");
            Console.WriteLine(" ");
            Console.WriteLine("#############################################################################");
            Console.WriteLine(currentTime + " | Error occured for user " + userName + " on " + machineName + " in program " + processName);
            Console.WriteLine(currentTime + " | Error: " + error.ToString());
            Console.WriteLine("#############################################################################");
            Console.WriteLine(" ");
            Console.WriteLine(" ");
            Console.WriteLine(" ");
            Console.ResetColor();
        }
    }
}