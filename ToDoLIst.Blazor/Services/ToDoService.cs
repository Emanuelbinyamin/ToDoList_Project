using System.Diagnostics.Metrics;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using ToDoLIst.Model;

namespace ToDoLIst.Blazor.Services
{
    public class ToDoService
    {
        // #####################################################################################################################################################################
        // #####################################################################################################################################################################

        //attribute type of HttpClient,
        private readonly HttpClient _httpClient;

        //constructor action that accepts a parameter of this type and places it in an attribute
        public ToDoService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        // כתובת השירות אליו פונים
        const string URL = "https://localhost:7105/api/ToDo";


        // כל הפניות שלנו מול ה-היי.פי.איי צריכות להיות אסינכרוניות - TASK
        // #####################################################################################################################################################################

        public async Task Delete(int id)// מחיקת משימה // The reference will be to the Delete type API - only an identifier (id) is sent to it.
        {
            var response = await _httpClient.DeleteAsync($"{URL}/{id}");
            response.EnsureSuccessStatusCode();
        }        

        // #####################################################################################################################################################################

        public async Task Update(int id, string description)// עדכון משימה // The reference will be to an API of type Put - the information should be sent to it in content. and send him an ID.
        {
            var content = new StringContent(JsonSerializer.Serialize(description), Encoding.UTF8, "application/json");

            var response = await _httpClient.PutAsync($"{URL}/{id}", content);
            response.EnsureSuccessStatusCode();
        }

        // #####################################################################################################################################################################

        public async Task Create(string description)// הוספת משימה // The reference will be to the : Post , type API -> the information should be sent to it in the " content " .   No ID is sent to him.
        {
            var content = new StringContent(JsonSerializer.Serialize(description), Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(URL, content);
            //  כאן לא צריך להוסיף לכתובת ה-"היי.פי.איי" כלום, כי ערך ברירת המחדל של הפנייה ל - "היי.פי.איי"  הוא ריק
            // in the API defined for adding a task - [HttpPost] ,Different from what was defined for task SetCompleted - [HttpPut("SetCompleted/{id}")]  

            response.EnsureSuccessStatusCode();
        }

        // #####################################################################################################################################################################

        public async Task SetCompleted(int id, bool isComplete) // עדכון ביצוע משימה
        {
            var content = new StringContent(JsonSerializer.Serialize(isComplete), Encoding.UTF8, "application/json");
            //A variable of the StringContent type that corresponds to Json (JsonSerializer) 
            //and also specifies a suitable encoding for it (Encoding - in general, adaptation to the language).

            var response = await _httpClient.PutAsync($"{URL}/SetCompleted/{id}/", content);// the request is type of: put - updating..
            response.EnsureSuccessStatusCode();
        }

        // #####################################################################################################################################################################

        public async Task<List<ToDoItem>> Read()
        {
            //An asynchronous operation that /addresses\ the API service,
            //+ /receives\ a JSON string from it
            //+ /returns\ a list of Country.


            // כתובת השירות אליו פונים
            //כדי שיהיה יותר נוח לשנות ערך פרמטר זה, נפריד את הערך שלו למשתנה נפרד
            var response = await _httpClient.GetAsync(URL);

            // קבלת תשובה משירות זה ושמירה שלה
            response.EnsureSuccessStatusCode();

            // Reading the response as a JSON string,
            // adding a custom changing to a list of Country objects
            var jsonString = await response.Content.ReadAsStringAsync();
            var options = new JsonSerializerOptions
            { PropertyNamingPolicy = JsonNamingPolicy.CamelCase, };

            return JsonSerializer.Deserialize<List<ToDoItem>>(jsonString, options);
        }
        public async Task MoveUp(int id)
        {
            var response = await _httpClient.PutAsync($"{URL}/MoveUp/{id}", null);
            response.EnsureSuccessStatusCode();
        }

        public async Task MoveDown(int id)
        {
            var response = await _httpClient.PutAsync($"{URL}/MoveDown/{id}", null);
            response.EnsureSuccessStatusCode();
        }
        // #####################################################################################################################################################################
        // #####################################################################################################################################################################

    }
}
