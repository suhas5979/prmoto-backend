using ExcelDataReader;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace PaynowAPI.BusinessService.Common
{
    public class ExcelUtil
    {
        public async Task<string> ConvertExcelToJson(string excelFileUrl)
        {
            // string excelFileUrl = "https://bumppy.in/anlook/api/v1/uploads/campaigns/A1002_Book2.xlsx";

            try
            {
                byte[] excelData = await DownloadExcelFile(excelFileUrl);
                string jsonResult = ConvertExcelToJson(excelData);
                return jsonResult;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                return ex.ToString();
            }
        }

        private static async Task<byte[]> DownloadExcelFile(string url)
        {
            using HttpClient client = new HttpClient();
            return await client.GetByteArrayAsync(url);
        }

        private static string ConvertExcelToJson(byte[] excelData)
        {
            using var memoryStream = new MemoryStream(excelData);
            System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);

            using IExcelDataReader reader = ExcelReaderFactory.CreateReader(memoryStream);
            var result = new List<Dictionary<string, object>>();

            reader.Read(); // Read header row
            var headers = new List<string>();
            for (int i = 0; i < reader.FieldCount; i++)
            {
                headers.Add(reader.GetString(i));
            }

            while (reader.Read())
            {
                var row = new Dictionary<string, object>();
                for (int i = 0; i < reader.FieldCount; i++)
                {
                    row[headers[i]] = reader.GetValue(i);
                }
                result.Add(row);
            }

            return JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true });
        }

        public class CampaignExcelFormat
        {
            public string countryCode { get; set; }
            public string mobileNumber { get; set; }
            public string var1 { get; set; }
            public string var2 { get; set; }
            public string var3 { get; set; }
            public string var4 { get; set; }
            public string var5 { get; set; }
            public string var6 { get; set; }
            public string var7 { get; set; }
            public string var8 { get; set; }
            public string var9 { get; set; }
            public string var10 { get; set; }
        }
    }
}
