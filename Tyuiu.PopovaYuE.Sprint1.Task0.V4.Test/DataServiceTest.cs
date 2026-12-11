using Tyuiu.PopovaYuE.Sprint1.Task0.V4.Lib;
namespace Tyuiu.PopovaYuE.Sprint1.Task0.V4.Test
{
    public class DataServiceTest
    {
        [SetUp]
        public void Setup()   
        {
        }

        [Test]
        public void Test1()
        {
            DataService ds = new DataService();
            var res = ds.Calculate();
            Assert.AreEqual(6, res);
        }
    }
    
}