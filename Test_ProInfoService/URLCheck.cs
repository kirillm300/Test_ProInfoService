using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test_ProInfoService
{
    public class URLCheck : ICheck
    {
        private readonly string _url;
        public string Name => $"Адрес сайта: {_url}";

        public URLCheck(string url) => _url = url;

        public async Task<CheckResult> ExecuteAsync()
        {
            using var client = new HttpClient();
            try
            {
                var response = await client.GetAsync(_url);
                return new CheckResult
                {
                    Name = Name,
                    Success = response.IsSuccessStatusCode,
                    Message = $"StatusCode: {(int)response.StatusCode}"
                };
            }
            catch (Exception ex)
            {
                return new CheckResult { Name = Name, Success = false, Message = ex.Message };
            }
        }
    }
}
