using Microsoft.VisualStudio.TestTools.UnitTesting;
using ConsoleApp12;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace ConsoleApp12.Tests
{
    [TestClass()]
    public class ProgramTests
    {
        [TestMethod()]
        [DataRow("A",100,80000)]
        [DataRow("B", 100, 60000)]
        [DataRow("C", 100, 80000)]
        [DataRow("D", 10, 80000)]






        public void adoTest(string adoKategoria, int terulet, int eredmeny)
        {
            Assert.AreEqual(eredmeny, Program.ado(adoKategoria, terulet));
        }
    }
}