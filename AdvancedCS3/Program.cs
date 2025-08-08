namespace AdvancedCS3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Non-Generic Collection [hash table]
            //Hashtable phoneBook = new Hashtable(new StringEqualityComparer())
            //{
            //    {"Mona", 111 },
            //    {"Salma", 222 },
            //    {"Amr",666 }
            //};
            //foreach (DictionaryEntry phone in phoneBook)//var, object 
            //{
            //    Console.WriteLine(phone);
            //    Console.WriteLine(phone.Key + " " + phone.Value);
            //}
            //foreach (string phone in phoneBook.Keys)
            //    Console.WriteLine(phone);
            //foreach (int phone in phoneBook.Values)
            //{ Console.WriteLine(phone); }
            //phoneBook.Add("Mona", 111);
            //phoneBook.Add("Ali", null);//valid
            ////phoneBook.Add(null, 444);//not valid

            #region Indexer
            //Console.WriteLine(PhoneBook["mona"]);
            //PhoneBook["mona"] = 1212;
            //Console.WriteLine(PhoneBook["mona"]);

            //phoneBook["Rana"] = 125; // rana key not in the hash table so it is added 
            //if (!phoneBook.ContainsKey("Rana"))
            //    phoneBook.Add("Rana",123);
            //else Console.WriteLine("sorry this key is already existed");

            //phoneBook.Add("mona", 1322);/it will be added unless you add class constructor
            #endregion
            #endregion
            #region Generic Collection [Dictionary]
            //Dictionary<string, int> PhoneBook = new Dictionary<string, int>(new StringEqualityComparer())
            //{
            //    {"Mona", 111 },
            //    {"Salma", 222 },
            //    {"Amr",666 }
            //};
            //KeyValuePair<string, int>[] array =
            //{
            //    new ("mona",213),
            //    new KeyValuePair<string, int>("ahmed",1342)
            //};
            //PhoneBook = new Dictionary<string, int>(array);//mona 213, ahmed 1342

            //foreach (string phone in PhoneBook.Keys)
            //{
            //    Console.WriteLine(phone);
            //}
            //foreach (int phone in PhoneBook.Values)
            //{
            //    Console.WriteLine(phone);
            //}
            //foreach (KeyValuePair<string, int> item in PhoneBook)
            //{
            //    Console.WriteLine(item);
            //}

            //Employee employee01 = new Employee(10, "rana", 5000);
            //Employee employee02 = new Employee(20, "salma", 1000);
            //Employee employee03 = new Employee(30, "ali", 7000);
            //Employee employee04 = new Employee(40, "ali", 8000);

            //Dictionary<Employee, string> employees = new()
            //{
            //    [employee01] = "first",
            //    [employee02] = "second",
            //    [employee03] = "third",
            //    [employee04] = "forth"
            //};
            //foreach (var employee in employees)
            //{
            //    Console.WriteLine(employee);
            //}
            #region Indexer
            //Console.WriteLine(PhoneBook["dalia"]);//exception (not found)
            //bool result = PhoneBook.TryGetValue("dalia", out int num);
            //Console.WriteLine(result);
            //Console.WriteLine(num);

            //if (PhoneBook.ContainsKey("dalia"))
            //{
            //    Console.WriteLine(PhoneBook["dalia"]);
            //}
            //else Console.WriteLine("keys not contain this key");

            #endregion
            #endregion
            #region Generic collection [Sorted Dictionary]
            //sort in ascending order. using string comparer(decs) sorts descending
            //SortedDictionary<string, int> phoneBook = new SortedDictionary<string, int>(new StringComparer())
            //{
            //    ["salma"] = 111,
            //    ["omar"] = 222,
            //    ["rawan"] = 333,
            //    ["yasmin"] = 444,
            //    ["ali"] = 818
            //};
            //foreach (var phone in phoneBook) Console.WriteLine(phone);

            //Employee employee01 = new Employee(10, "rana", 5000);
            //Employee employee02 = new Employee(20, "salma", 1000);
            //Employee employee03 = new Employee(30, "ali", 7000);
            //Employee employee04 = new Employee(40, "ali", 8000);

            ////sorted dictionary sort by key using icomparable. when key is employee it can't
            ////be sorted(icomparable can't recognize it) so you should use icomparable in employee
            //SortedDictionary<Employee, string> employees = new(new EmployeeNameComparer())
            //{
            //    [employee01] = "first",
            //    [employee02] = "second",
            //    [employee03] = "third",
            //    [employee04] = "forth"
            //};
            //foreach (var employee in employees)
            //{
            //    Console.WriteLine(employee);
            //}
            #endregion
            #region SortedList
            //SortedList<string, int> phoneBook = new SortedList<string, int>(new StringComparer())
            //{
            //    ["salma"] = 111,//0
            //    ["omar"] = 222,//1
            //    ["rawan"] = 333,//2
            //    ["yasmin"] = 444,//3
            //    ["ali"] = 818//4
            //};
            //int number =phoneBook.GetValueAtIndex(1);
            //Console.WriteLine(number);
            //string name = phoneBook.GetKeyAtIndex(1);
            //Console.WriteLine(name);
            //foreach (var phone in phoneBook) Console.WriteLine(phone);
            #endregion
            #region Generic [HashSet]
            //HashSet<string> names = new HashSet<string>(new StringEqualityComparer());
            //names.Add("Ahmed");
            //names.Add("omar");
            //names.Add("yasmin");
            //names.Add("ahmed");
            //names.Add("yasmin");
            //foreach (string name in names) Console.WriteLine(name);

            //HashSet<Employee> employees = new HashSet<Employee>() {
            //    new Employee(10,"omar",1000),
            //    new Employee(20,"mona",5000),
            //    new Employee(10,"omar",1000),
            //    new Employee(30,"amr",9000),
            //    new Employee(10,"omar",1000),
            //    new Employee(20,"mona",5000),
            //};
            //foreach (var employee in employees)
            //{
            //    Console.WriteLine(employee);
            //}

            //HashSet<Car> cars = new HashSet<Car>();
            //cars.Add(new Car(10, "bmw", 290));
            //cars.Add(new Car(20, "audi", 100));
            //cars.Add(new Car(30, "byd", 200));
            //cars.Add(new Car(10, "bmw", 290));
            //cars.Add(new Car(20, "audi", 100));
            //foreach (Car car in cars)
            //{
            //    Console.WriteLine(car);
            //}

            HashSet<int> numbers01 = new HashSet<int>() { 1, 2, 3, 4, 5 };
            HashSet<int> numbers02 = new HashSet<int>() { 1, 2, 3, 4, 5, 6, 7, 8 };
            numbers01.UnionWith(numbers02);
            foreach (int i in numbers01) Console.WriteLine(i);
            #endregion
        }
    }
}
/*
 * HashTable:
 * ==========
 * key_value pair that has a unique key.
 * key can't be null but value can be null.
 * time complexity is O(1) for most common operations 
 * ------------------------------------------------------------------------------
 * Sorted List:
 * ============
 * sorted by key ascending
 * use array to store key-value pair, sorted dictionary uses binary search tree
 * more memory efficiency than sorted dictionary
 * insertion and removal operations are O(n), access a value by key O(log n)
 * can access element by index
 * -------------------------------------------------------------------------------
 * HashSet:
 * ========
 * unique elements, add dublicated elements => no error or exception (return false) 
 * unordered
 * look up O(1)
 * list is memory efficency than HashSet 
 */