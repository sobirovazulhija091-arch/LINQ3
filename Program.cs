using System.ComponentModel.DataAnnotations;
var words = new List<string>
{
    "apple", "banana", "pear", "kiwi", "apricot", "plum"
};
// var wo = from w in words  select w.StartsWith("a") ;
// foreach (var item in wo)
// {
//  Console.WriteLine(item);   
// }
// var ws = from w in words orderby w.Length   
// select w;
// foreach (var item in ws)
// {
//  Console.WriteLine(item);   
// }
// var ws1 = from w in words select w into a select new {Word=words,le=a.Length};
// foreach (var item in ws1)
// {
//  Console.WriteLine(item);   
// }

var s1 = new Student(){Id=1,FullName="Qodirova Nozia",Age=19,GPA=3.2};
var s2 = new Student(){Id=2,FullName="Sobirova Zulhija",Age=26,GPA=3.8};
var s3 = new Student(){Id=3,FullName="Abduloev Parviz",Age=18,GPA=4};
var s4 = new Student(){Id=4,FullName="Muzafarov Abdulo",Age=13,GPA=2.1};
var student = new List<Student>(){s1,s2,s3,s4};
// var stu =  student .Where(a=>a.Age>=18) .Select(a=>a.FullName+" "+a.Age);
// var stu =  student .OrderByDescending(a=>a.GPA) .Select(a=>a.FullName+" "+a.GPA);
// var stu =  student .OrderByDescending(a=>a.GPA) .Select(a=>a.FullName).First() ;
// Console.WriteLine(stu);
// foreach (var item in stu)
// {
//  Console.WriteLine(item);   
// }
//  var stu =  student .Min(a=>a.GPA) ;
//  var stu =  student .Max(a=>a.GPA) ;
//  var stu =  student .Average(a=>a.GPA) ;
// Console.WriteLine(stu);
// var stu = student .Where(a=>a.Age<=18) .Select(a=>a.FullName).Count();
// var stu = student .Where(a=>a.Age>=18 && a.Age<=25) .Select(a=>a.FullName).Count();
// var stu = student .Where(a=>a.Age>=25) .Select(a=>a.FullName).Count();
// Console.WriteLine(stu);
var citiesA = new[] { "Dushanbe", "Khujand", "Bokhtar" };
var citiesB = new[] { "Khujand", "Istaravshan", "Dushanbe" };
// var ci = citiesA .Intersect(citiesB);
// var ci = citiesA .Union(citiesB);
// var ci = from c in citiesA select c;
// foreach (var item in ci)
// {
// 
    //  Console.WriteLine(item);
// }
// var ci = citiesA .Intersect(citiesB);
var emails = new List<string>
{
    "john@example.com","mary@example.com","alex@example.com",
    "john@example.com","sara@example.com","alex@example.com"};
    // var e = emails .Distinct();
    // var e = emails .Where(a=>emails.Count(b=>b==a)>1) .Distinct();
    // foreach (var item in e)
    // {
    //      Console.WriteLine(item);
    // }
//  var stuq = from s in  student select s.FullName+" "+s.Age+" "+s.GPA;
//   foreach (var item in stuq)
//     {
//          Console.WriteLine(item);
//     }
//  var stum =  student .Select(a=>a.FullName+" "+a.Age+" "+a.GPA) ;
//   foreach (var item in stum)
//     {
//          Console.WriteLine(item);
//     }
// Console.WriteLine(stu);
// Console.WriteLine(stu);
var arr = new[] {1,2,3,4,5,6,7,8,9};
// var num = arr .Where(a=>a%2==0);
// var num = arr .OrderByDescending(a=>a);
// var num = arr .Select(a=>a*10);
// foreach (var item in num)
// {
    //  Console.WriteLine(item);
// }

var o1 = new Order { Id = 1, Amount = 100m, IsPaid = false};
var o2 = new Order { Id = 2, Amount = 200m, IsPaid = true};
var o3 = new Order { Id = 3, Amount = 150m, IsPaid = false };
var o4 =  new Order { Id = 4, Amount = 250m, IsPaid = true};
var order = new List<Order>(){o1,o2,o3,o4};
// var ors = order .Where(a=>a.IsPaid==false) .Select(a=>a.Amount).Count();
    //  Console.WriteLine(ors);
// var ors = order .Where(a=>a.IsPaid==true) .Sum(a=>a.Amount);
//      Console.WriteLine(ors);
// var ors = order .OrderByDescending(a=>a.Amount).Select(a=>a.Amount).First();
// Console.WriteLine(ors);
 var products = new List<string>{"Apple", "Banana", "Grapes","apricot","Orange",   "Pineapple"};
//  string search = "ap";
// var se = products .Where(p => p.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
    // foreach (var item in se)
    // {
        //  Console.WriteLine(item);
    // }
//  string search = "Apple";
// indexof(0,-1) == contains(true,false)
    // var se = products .Contains(search);
    //  Console.WriteLine(se);
    // var se = products .OrderBy(p=>p).Select(p=>p);
    //  foreach (var item in se)
    // {
    //      Console.WriteLine(item);
    // }
// EXPLAIATION
// Why IQueryable is dangerous

// Runs queries on the database only when needed → can hit DB many times.

// Complex queries can be slow.

// Errors show up only at runtime.

//  Executes immediately

// .ToList(), .ToArray(), .Count(), .First(), .Single(), .Any(), .Sum()
// Executes lazily

// .Where(), .Select(), .OrderBy(), .Skip(), .Take(), .Distinct()

// Tip: Immediate = runs now, Lazy = runs later.
// “Lazy LINQ waits, Immediate LINQ takes.”

// Lazy → waits until you ask (e.g., Where, Select)

// Immediate → takes action right away (e.g., ToList, Count, First)


// var result = student
//     .Where(s => s.GPA > 3)
//     .Select(s => s.FullName)
//     .Count();
// >>this is ture 
    // Console.WriteLine(result);