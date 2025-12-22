using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Test
{
    [TestClass]
    public class RecensioneTest
    {
        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void SetValueMinore1()
        {
            var recensione = new Recensione();
            recensione.Valore = 0;
        }

        [TestMethod]
        public void SetValueMinore1_MantieneIlVecchioValore()
        {
            var recensione = new Recensione();
            recensione.Valore = 3;

            try
            {
                recensione.Valore = 0;
            }
            catch
            {
            }

            Assert.AreEqual(3, recensione.Valore);
        }


        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void SetValueMaggiore5()
        {
            var recensione = new Recensione();
            recensione.Valore = 6;
        }

        [TestMethod]
        public void SetValueValido()
        {
            var recensione = new Recensione();
            recensione.Valore = 3;
            Assert.AreEqual(3, recensione.Valore);
        }

        [TestMethod]
        public void IlValueNonEMaiUgualeAZero()
        {
            var recensione = new Recensione();
            Assert.AreNotEqual(0, recensione.Valore);
        }
    }
}
