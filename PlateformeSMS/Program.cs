using Oracle.ManagedDataAccess.Client;
using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace SmsAutomation
{
    class Program
    {
        static async Task Main(string[] args)
        {
            string baseUrl = "http://10.118.1.104:8081";

            try
            {

                //verifier si insertion terminée ou non
                //Console.WriteLine("Surveillance de sms_notification_log en cours...");
                //string lastSeenId = GetLastLogId();

                //while (true)
                //{
                //    string currentLastId = GetLastLogId();

                //    if (currentLastId != lastSeenId)
                //    {
                //        Console.WriteLine($"Nouvelle insertion détectée : ID = {currentLastId}");
                //        lastSeenId = currentLastId;
                //    }

                //    Thread.Sleep(5000); // Attendre 5 secondes avant de vérifier à nouveau
                //}

                //



                //Console.WriteLine("Étape 1 : Export des notifications SMS par agence...");
                //var exportResponse = await CallEndpoint($"{baseUrl}/api/ExportSmsNotificationsByAgence");
                //Console.WriteLine("Réponse export :");
                //Console.WriteLine(exportResponse);

                //Console.WriteLine("\nÉtape 2 : Envoi des fichiers SMS...");
                //var sendResponse = await CallEndpoint($"{baseUrl}/api/BulkSMSSendFile");
                //Console.WriteLine("Réponse envoi :");
                //Console.WriteLine(sendResponse);

                Console.WriteLine("\n✔️ Processus terminé avec succès.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("❌ Erreur : " + ex.Message);
            }

            Console.WriteLine("\nAppuyez sur une touche pour quitter...");
            Console.ReadKey();
        }



        static string GetLastLogId()
        {
            try
            {
                  string cnx_token_digital19c = @"DATA SOURCE = spri-oradb-01:1521 / digital; PERSIST SECURITY INFO = True; USER ID =DIGITAL ; PASSWORD=digital";
        string connectionString= cnx_token_digital19c;
                using (OracleConnection con = new OracleConnection(connectionString))
                {
                    con.Open();

                    string sql = "SELECT id_log FROM sms_notification_log ORDER BY inserted_at DESC FETCH FIRST 1 ROWS ONLY";
                    using (OracleCommand cmd = new OracleCommand(sql, con))
                    {
                        var result = cmd.ExecuteScalar();
                        return result?.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur Oracle : " + ex.Message);
                return null;
            }
        }

        static async Task<string> CallEndpoint(string url)
        {
            using var client = new HttpClient();
            var response = await client.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"Erreur HTTP : {response.StatusCode}");
            }

            return await response.Content.ReadAsStringAsync();
        }
    }
}

