using NUnit.Framework;
using System;
using PeopleProject;

namespace PeopleProject.Tests
{
    [TestFixture]
    public class PeopleTests
    {
        private People _people;

        [SetUp]
        public void Setup()
        {
            _people = new People();
            _people.UjSzemely(10);
            _people.UjSzemely(25);
            _people.UjSzemely(40);
            _people.UjSzemely(50);
            _people.UjSzemely(70);
        }

        [Test]
        public void AtlagEletkor_TeljesIntervallum_HelyesAtlag()
        {
            double eredmeny = _people.AtlagEletkor(0, 100);
            Assert.That(eredmeny, Is.EqualTo(39.0));
        }

        [Test]
        public void AtlagEletkor_SzukitettIntervallum_HelyesAtlag()
        {
            double eredmeny = _people.AtlagEletkor(50, 70);
            Assert.That(eredmeny, Is.EqualTo(60.0));
        }

        [Test]
        public void AtlagEletkor_HatárErték_HelyesAtlag()
        {
            double eredmeny = _people.AtlagEletkor(40, 40);
            Assert.That(eredmeny, Is.EqualTo(40.0));
        }

        [Test]
        public void AtlagEletkor_MinNagyobbMintMax_ArgumentExceptiontDob()
        {
            Assert.Throws<ArgumentException>(
                () => _people.AtlagEletkor(50, 10)
            );
        }

        [Test]
        public void AtlagEletkor_NegativMin_ArgumentExceptiontDob()
        {
            Assert.Throws<ArgumentException>(
                () => _people.AtlagEletkor(-1, 50)
            );
        }

        [Test]
        public void AtlagEletkor_NincsSzemelyAzIntervallumban_InvalidOperationExceptiontDob()
        {
            Assert.Throws<InvalidOperationException>(
                () => _people.AtlagEletkor(100, 200)
            );
        }

        [Test]
        public void AtlagEletkor_UresLista_InvalidOperationExceptiontDob()
        {
            People uresPeople = new People();
            Assert.Throws<InvalidOperationException>(
                () => uresPeople.AtlagEletkor(10, 50)
            );
        }

        [Test]
        public void UjSzemely_ErvenytelenEletkor_ArgumentExceptiontDob()
        {
            Assert.Throws<ArgumentException>(
                () => _people.UjSzemely(-5)
            );
        }
    }
}