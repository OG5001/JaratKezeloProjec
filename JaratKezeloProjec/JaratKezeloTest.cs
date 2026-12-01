using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;

namespace JaratKezeloProjec
{
    [TestFixture]
    internal class JaratKezeloTest
    {
        JaratKezelo jaratKezelo;

        [SetUp]
        public void Setup()
        {
            jaratKezelo = new JaratKezelo();
        }
        [Test]
        public void UjJarat_()
        {
            
            Assert.That(() => jaratKezelo.UjJarat("1111", "Budapest", "Peking", new DateTime(2028, 5, 10, 7, 0, 0), 0), Throws.Nothing);


        }
        [Test]
        public void EgyediAzonosito()
        {
            jaratKezelo.UjJarat("1111", "Budapest", "Peking", new DateTime(2028, 5, 10, 7, 0, 0), 0);
            Assert.That(() => jaratKezelo.UjJarat("1111", "Budapest", "Peking", new DateTime(2028, 5, 10, 7, 0, 0), 0), Throws.TypeOf<InvalidOperationException>());
        }

        [Test]
        public void IndulasAMultban()
        {
            Assert.That(() => jaratKezelo.UjJarat("1111", "Budapest", "Peking", new DateTime(2020, 5, 10, 7, 0, 0), 0), Throws.TypeOf<ArgumentException>());
        }

        [Test]
        public void NemLetezoJarat()
        {
            Assert.That(() => jaratKezelo.Keses("1111", 10), Throws.TypeOf<InvalidOperationException>());
        }

        [Test]
        public void Keses()
        {
            jaratKezelo.UjJarat("1111", "Budapest", "Peking", new DateTime(2028, 5, 10, 7, 0, 0), 0);
            jaratKezelo.Keses("1111", 10);
        }

        
    }
}
