using Common;
using HtmlAgilityPack;
using System.Diagnostics;
using System.Diagnostics.Metrics;
using System.Net;
using System.Timers;

namespace Parser
{
    internal class Program
    {
        public static float TimeUpdate = 60;
        public static int Month = 1;
        public static string Url = "https://pspu.ru/about_the_university/news/";
        public static System.Timers.Timer Timer;
        public static Stream streamFile = File.Create("debug.txt");
        public static TextWriterTraceListener Listner = new TextWriterTraceListener(streamFile);
        public static List<News> News = new List<News>();

        public static async Task Main(string[] args)
        {
            Trace.Listeners.Add(Listner);
            Trace.AutoFlush = true;

            Console.WriteLine("Введите частоту:");
            string timeUpdate = Console.ReadLine();
            if (timeUpdate != "")
                TimeUpdate = Convert.ToInt32(timeUpdate);

            Console.WriteLine("Введите частоту:");
            string period = Console.ReadLine();
            if (period != "")
                Month = Convert.ToInt32(period);

            Timer = new System.Timers.Timer(TimeUpdate*1000);
            Timer.Elapsed += TimerTick;
            Timer.Start();

            Console.Read();
        }
        public static void TimerTick(object sender, ElapsedEventArgs e)
        {
            SyncGetContent();
        }
        public static async void SyncGetContent()
        {
            string Content = await GetContent();
            ParseContent(Content);
        }
        public static async Task<string> GetContent()
        {
            try
            {
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(Url);
                using (HttpWebResponse response = (HttpWebResponse)await request.GetResponseAsync())
                {
                    using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                    {
                        string content = await reader.ReadToEndAsync();
                        Trace.WriteLine("Получение контента");
                        return content;
                    }
                }
            } catch (Exception ex)
            {
                Trace.WriteLine($"Error: {ex.Message} блаблабла");
                return null;
            }
        }
        public static void ParseContent(string Content)
        {
            try
            {
                News.Clear();
                HtmlDocument htmlDocument = new HtmlDocument();
                htmlDocument.LoadHtml(Content);
                var Doc = htmlDocument.DocumentNode;
                var ListNews = Doc.SelectNodes("//div[@class='news__desc']");

                foreach (var item in ListNews)
                {
                    string name = item.SelectSingleNode(".//h5")?.InnerText ?? "";
                    string description = item.SelectSingleNode(".//p")?.InnerText ?? "";
                    string date = item.SelectSingleNode(".//div[@class='news__date']")?.InnerText ?? "";
                    string src = item.SelectSingleNode(".//a").GetAttributeValue("href", "none");

                    DateTime newDate = DateTime.Parse(date);
                    News nNew = new News(name, description, newDate, src);
                    News.Add(nNew);
                    Console.WriteLine($"{name}, {description}, {newDate}, {src}");
                }
            }
            catch (Exception ex)
            {
                Trace.WriteLine("Error: " + ex.Message);
            }
        } 
    }
}