using System;
using System.IO;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using VRConTrain.Data;

namespace VRConTrain.Tests
{
    public sealed class JsonDataServiceTests
    {
        string _folder;

        [SetUp]
        public void SetUp()
        {
            _folder = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
            Directory.CreateDirectory(_folder);
        }

        [TearDown]
        public void TearDown() => Directory.Delete(_folder, true);

        [Test]
        public void SavedTrainees_AreStillThereAfterRestart()
        {
            var service = new JsonDataService(_folder);
            service.SaveTrainee(new Trainee { TraineeId = "1", DisplayName = "Ali", StaffId = "T-01", DateOfBirth = "01/02/2000", Site = "Depot", Role = "Driver" });
            service.SaveTrainee(new Trainee { TraineeId = "2", DisplayName = "Siti" });

            var trainees = new JsonDataService(_folder).GetTrainees();
            Assert.That(trainees.Count, Is.EqualTo(2));
            Assert.That(JsonUtility.ToJson(trainees[0]), Is.EqualTo(JsonUtility.ToJson(service.GetTrainees()[0])));
            Assert.That(trainees[1].DisplayName, Is.EqualTo("Siti"));
        }

        [Test]
        public void SavingTheSameTrainee_UpdatesInsteadOfDuplicating()
        {
            new JsonDataService(_folder).SaveTrainee(new Trainee { TraineeId = "1", DisplayName = "Ali" });
            new JsonDataService(_folder).SaveTrainee(new Trainee { TraineeId = "1", DisplayName = "Ali Bakar" });

            var trainees = new JsonDataService(_folder).GetTrainees();
            Assert.That(trainees.Count, Is.EqualTo(1));
            Assert.That(trainees[0].DisplayName, Is.EqualTo("Ali Bakar"));
        }

        [TestCase("{ \"Trainees\": [ { \"Displ")]
        [TestCase("")]
        public void DamagedFile_IsKeptAndStartsEmpty(string contents)
        {
            var path = Path.Combine(_folder, "trainees.json");
            File.WriteAllText(path, contents);
            LogAssert.Expect(LogType.Error, new Regex("can't be read"));

            var service = new JsonDataService(_folder);
            service.SaveTrainee(new Trainee { TraineeId = "1", DisplayName = "Ali" });

            Assert.That(service.GetTrainees().Count, Is.EqualTo(1));
            Assert.That(File.ReadAllText(path + ".damaged"), Is.EqualTo(contents));
        }
    }
}
