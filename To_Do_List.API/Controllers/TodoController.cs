using Microsoft.AspNetCore.Mvc;
using ToDoLIst.Model;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace To_Do_List.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TodoController : ControllerBase
    {

        /*@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@*/

        private static List<ToDoItem> items = new List<ToDoItem>();//empty
        private static void AddItems()
        {
                          //זו הפעולה הבונה שבמודל
            items.Add(new ToDoItem(0, "smile  :)  ") );
            items.Add(new ToDoItem(1, "eat!"));
            items.Add(new ToDoItem(2, "clean!"));
            items.Add(new ToDoItem(3, ".die."));
            items.Add(new ToDoItem(4, "take out the trash"));

        }

        static TodoController()
        {
            AddItems(); //initialize the list with some items
        }


        /*@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@*/
        /*@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@*/


        // GET: api/<TodoController>
        [HttpGet]
        public IEnumerable<ToDoItem> Get()//מחזירה ג'ייסון עם רשימת אובייקטים הכוללים את התכונות הנדרשות.
        {
            return items;
        }

        /*@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@*/

        // GET api/<TodoController>/5
        [HttpGet("{id}")]
        public ToDoItem Get(int id)
        {
            foreach(ToDoItem CurItem in items) 
            {
                if (CurItem.Id == id)
                    return CurItem;
            }
            return null;
        }

        /*@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@*/

        // POST api/<TodoController>
        [HttpPost]
        public void Post([FromBody] string description)
        {
            int id = items.Count;//+1
            items.Add(new ToDoItem(id, description));
        }

        /*@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@*/

        // PUT api/<TodoController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string description)
        {
            foreach (ToDoItem item in items)
            {
                if (item.Id == id) { item.Description = description; return; }
            }
        }

        /*@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@*/

        [HttpPut("SetCompleted/{id}")]  
        public void SetCompleted(int id, [FromBody] bool isComplete)  // שירות לפעולת עדכון, כמו כל פעולת עדכון- תהיה מסוג "פוט".שים 
        {
           foreach (ToDoItem item in items)
           {
               if (item.Id == id) { item.updatesTIME_itemIsComplete_IF(isComplete); return; }
           }
        }


        [HttpPut("MoveUp/{id}")]
        public void MoveUp(int id)
        {
            for (int i = 0; i < items.Count; i++)
            {
                if (i == id && i > 0)
                {
                    ToDoItem temp = items[i];
                    items[i] = items[i - 1];
                    items[i - 1] = temp;
                    return;
                }
            }
        }

        [HttpPut("MoveDown/{id}")]
        public void MoveDown(int id)
        {
            for (int i = 0; i < items.Count - 1; i++)
            {
                if (i == id)
                {
                    ToDoItem temp = items[i];
                    items[i] = items[i + 1];
                    items[i + 1] = temp;
                    return;
                }
            }
        }

        /*@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@*/

        // DELETE api/<TodoController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
            // Find the item with the given ID and remove it
            ToDoItem itemToRemove = null;
            foreach (ToDoItem item in items)
            {
                if (item.Id == id)
                {
                    itemToRemove = item;
                    break;
                }
            }

            if (itemToRemove != null)
            {
                int id_itemToRemove = itemToRemove.Id;
                items.Remove(itemToRemove);

                // Update IDs of the remaining items
                for (int i = id_itemToRemove; i < items.Count ; i++)
                {
                    items[i].Id = i ;
                }
            }
        }


        /*@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@*/







        /*@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@*/
        /*@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@*/
        /*@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@*/

    }
}
