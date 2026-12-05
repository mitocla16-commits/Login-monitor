using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Assignment_.Tests
{
    internal static class TestData
    {
        public static LoginAttempt Attempt(string user, string time, string ip, bool ok)
        {
            return new LoginAttempt
            {
                Username = user,
                Timestamp = DateTime.Parse(time),
                IpAddress = ip,
                Successful = ok
            };
        }
    }

    [TestClass]
    public class RepeatedFailureRuleTests
    {
        private readonly RepeatedFailureRule _rule = new RepeatedFailureRule();

        [TestMethod]
        public void ThreeFailuresForSameUser_IsFlagged()
        {
            var attempts = new List<LoginAttempt>
            {
                TestData.Attempt("alice", "2026-11-20T09:00:00", "10.0.0.1", false),
                TestData.Attempt("alice", "2026-11-20T09:01:00", "10.0.0.1", false),
                TestData.Attempt("alice", "2026-11-20T09:02:00", "10.0.0.1", false)
            };

            List<SecurityAlert> alerts = _rule.Evaluate(attempts);

            Assert.AreEqual(1, alerts.Count);
            Assert.AreEqual("alice", alerts[0].Subject);
            Assert.AreEqual(3, alerts[0].Evidence.Count);
        }

        [TestMethod]
        public void TwoFailures_IsNotFlagged()
        {
            var attempts = new List<LoginAttempt>
            {
                TestData.Attempt("carol", "2026-11-20T09:00:00", "10.0.0.2", false),
                TestData.Attempt("carol", "2026-11-20T09:01:00", "10.0.0.2", false)
            };

            Assert.AreEqual(0, _rule.Evaluate(attempts).Count);
        }

        [TestMethod]
        public void UsernameCaseDifferences_AreTreatedAsSameUser()
        {
            var attempts = new List<LoginAttempt>
            {
                TestData.Attempt("Alice", "2026-11-20T09:00:00", "10.0.0.1", false),
                TestData.Attempt("alice", "2026-11-20T09:01:00", "10.0.0.1", false),
                TestData.Attempt("ALICE", "2026-11-20T09:02:00", "10.0.0.1", false)
            };

            Assert.AreEqual(1, _rule.Evaluate(attempts).Count);
        }
    }

    [TestClass]
    public class SuccessAfterFailuresRuleTests
    {
        private readonly SuccessAfterFailuresRule _rule = new SuccessAfterFailuresRule();

        [TestMethod]
        public void SuccessAfterThreeFailures_IsFlagged()
        {
            var attempts = new List<LoginAttempt>
            {
                TestData.Attempt("alice", "2026-11-20T09:00:00", "10.0.0.1", false),
                TestData.Attempt("alice", "2026-11-20T09:01:00", "10.0.0.1", false),
                TestData.Attempt("alice", "2026-11-20T09:02:00", "10.0.0.1", false),
                TestData.Attempt("alice", "2026-11-20T09:03:00", "10.0.0.1", true)
            };

            List<SecurityAlert> alerts = _rule.Evaluate(attempts);

            Assert.AreEqual(1, alerts.Count);
            Assert.AreEqual(4, alerts[0].Evidence.Count);
        }

        [TestMethod]
        public void SuccessAfterTwoFailures_IsNotFlagged()
        {
            var attempts = new List<LoginAttempt>
            {
                TestData.Attempt("carol", "2026-11-20T09:00:00", "10.0.0.2", false),
                TestData.Attempt("carol", "2026-11-20T09:01:00", "10.0.0.2", false),
                TestData.Attempt("carol", "2026-11-20T09:02:00", "10.0.0.2", true)
            };

            Assert.AreEqual(0, _rule.Evaluate(attempts).Count);
        }

        [TestMethod]
        public void SuccessInTheMiddle_ResetsTheFailureStreak()
        {
            var attempts = new List<LoginAttempt>
            {
                TestData.Attempt("bob", "2026-11-20T09:00:00", "10.0.0.3", false),
                TestData.Attempt("bob", "2026-11-20T09:01:00", "10.0.0.3", false),
                TestData.Attempt("bob", "2026-11-20T09:02:00", "10.0.0.3", true),
                TestData.Attempt("bob", "2026-11-20T09:03:00", "10.0.0.3", false),
                TestData.Attempt("bob", "2026-11-20T09:04:00", "10.0.0.3", true)
            };

            Assert.AreEqual(0, _rule.Evaluate(attempts).Count);
        }

        [TestMethod]
        public void AttemptsOutOfOrder_AreSortedByTimeBeforeChecking()
        {
            var attempts = new List<LoginAttempt>
            {
                TestData.Attempt("alice", "2026-11-20T09:03:00", "10.0.0.1", true),
                TestData.Attempt("alice", "2026-11-20T09:02:00", "10.0.0.1", false),
                TestData.Attempt("alice", "2026-11-20T09:00:00", "10.0.0.1", false),
                TestData.Attempt("alice", "2026-11-20T09:01:00", "10.0.0.1", false)
            };

            Assert.AreEqual(1, _rule.Evaluate(attempts).Count);
        }
    }

    [TestClass]
    public class HighIpActivityRuleTests
    {
        private readonly HighIpActivityRule _rule = new HighIpActivityRule();

        private static List<LoginAttempt> AttemptsFromOneIp(int count)
        {
            var list = new List<LoginAttempt>();
            for (int i = 0; i < count; i++)
                list.Add(TestData.Attempt("user" + i, "2026-11-20T09:00:00", "10.0.0.99", true));
            return list;
        }

        [TestMethod]
        public void ElevenAttemptsFromOneIp_IsFlagged()
        {
            List<SecurityAlert> alerts = _rule.Evaluate(AttemptsFromOneIp(11));

            Assert.AreEqual(1, alerts.Count);
            Assert.AreEqual("10.0.0.99", alerts[0].Subject);
        }

        [TestMethod]
        public void ExactlyTenAttemptsFromOneIp_IsNotFlagged()
        {
            Assert.AreEqual(0, _rule.Evaluate(AttemptsFromOneIp(10)).Count);
        }
    }

    [TestClass]
    public class SecurityAnalyserTests
    {
        [TestMethod]
        public void NullOrEmptyData_ReturnsNoAlerts()
        {
            string logPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".txt");
            var analyser = new SecurityAnalyser(new EventLogger(logPath));

            Assert.AreEqual(0, analyser.Analyse(null).Count);
            Assert.AreEqual(0, analyser.Analyse(new List<LoginAttempt>()).Count);
        }

        [TestMethod]
        public void AliceScenario_RaisesRepeatedFailuresAndSuccessAfterFailures()
        {
            string logPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".txt");
            var analyser = new SecurityAnalyser(new EventLogger(logPath));
            var attempts = new List<LoginAttempt>
            {
                TestData.Attempt("alice", "2026-11-20T09:00:00", "10.0.0.1", false),
                TestData.Attempt("alice", "2026-11-20T09:01:00", "10.0.0.1", false),
                TestData.Attempt("alice", "2026-11-20T09:02:00", "10.0.0.1", false),
                TestData.Attempt("alice", "2026-11-20T09:03:00", "10.0.0.1", true)
            };

            List<SecurityAlert> alerts = analyser.Analyse(attempts);

            Assert.AreEqual(2, alerts.Count);
            Assert.IsTrue(alerts.Any(a => a.Type == "Repeated failures"));
            Assert.IsTrue(alerts.Any(a => a.Type == "Success after failures"));

            File.Delete(logPath);
        }
    }

    [TestClass]
    public class EventLoggerTests
    {
        [TestMethod]
        public void Log_WritesAlertToFile()
        {
            string logPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".txt");
            var logger = new EventLogger(logPath);
            var alerts = new List<SecurityAlert>
            {
                new SecurityAlert("Repeated failures", "alice", "3 failed login attempts", new List<LoginAttempt>())
            };

            logger.Log(alerts);

            string text = File.ReadAllText(logPath);
            StringAssert.Contains(text, "Repeated failures");
            StringAssert.Contains(text, "alice");

            File.Delete(logPath);
        }

        [TestMethod]
        public void Log_WithDefaultConstructor_DoesNotThrow()
        {
            var logger = new EventLogger();

            logger.Log(new List<SecurityAlert>());

            if (File.Exists("monitoring_log.txt"))
                File.Delete("monitoring_log.txt");
        }
    }

    [TestClass]
    public class LoginDataLoaderTests
    {
        private static string WriteTempJson(string content)
        {
            string path = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".json");
            File.WriteAllText(path, content);
            return path;
        }

        [TestMethod]
        public void ValidFile_LoadsAllRecords()
        {
            string path = WriteTempJson(
                "[{\"username\":\"alice\",\"timestamp\":\"2026-11-20T09:00:00\",\"ipAddress\":\"192.168.1.10\",\"successful\":false}," +
                "{\"username\":\"bob\",\"timestamp\":\"2026-11-20T10:00:00\",\"ipAddress\":\"192.168.1.11\",\"successful\":true}]");

            List<LoginAttempt> result = new LoginDataLoader().LoadFromJson(path);

            Assert.AreEqual(2, result.Count);
            Assert.AreEqual("alice", result[0].Username);
            Assert.IsFalse(result[0].Successful);

            File.Delete(path);
        }

        [TestMethod]
        public void InvalidRecords_AreSkippedAndValidOnesLoaded()
        {
            string path = WriteTempJson(
                "[{\"username\":\"alice\",\"timestamp\":\"2026-11-20T09:00:00\",\"ipAddress\":\"192.168.1.10\",\"successful\":false}," +
                "{\"timestamp\":\"2026-11-20T09:05:00\",\"ipAddress\":\"192.168.1.10\",\"successful\":false}," +
                "{\"username\":\"mallory\",\"timestamp\":\"not-a-date\",\"ipAddress\":\"192.168.1.20\",\"successful\":false}," +
                "{\"username\":\"mallory\",\"timestamp\":\"2026-11-20T09:10:00\",\"ipAddress\":\"999.1.1.1\",\"successful\":false}," +
                "{\"username\":\"mallory\",\"timestamp\":\"2026-11-20T09:12:00\",\"ipAddress\":\"192.168.1.20\",\"successful\":\"yes\"}," +
                "42]");

            List<LoginAttempt> result = new LoginDataLoader().LoadFromJson(path);

            Assert.AreEqual(1, result.Count);

            File.Delete(path);
        }

        [TestMethod]
        public void MissingFile_ReturnsEmptyList()
        {
            List<LoginAttempt> result = new LoginDataLoader().LoadFromJson(@"C:\does\not\exist.json");

            Assert.AreEqual(0, result.Count);
        }

        [TestMethod]
        public void MalformedJson_ReturnsEmptyList()
        {
            string path = WriteTempJson("[{\"username\":\"alice\"");

            List<LoginAttempt> result = new LoginDataLoader().LoadFromJson(path);

            Assert.AreEqual(0, result.Count);

            File.Delete(path);
        }

        [TestMethod]
        public void JsonThatIsNotAnArray_ReturnsEmptyList()
        {
            string path = WriteTempJson("{\"username\":\"alice\"}");

            List<LoginAttempt> result = new LoginDataLoader().LoadFromJson(path);

            Assert.AreEqual(0, result.Count);

            File.Delete(path);
        }
    }

    [TestClass]
    public class LoginDataServiceTests
    {
        private readonly LoginDataService _service = new LoginDataService();

        private static List<LoginAttempt> Sample()
        {
            return new List<LoginAttempt>
            {
                TestData.Attempt("bob",   "2026-11-20T10:00:00", "10.0.0.3", true),
                TestData.Attempt("alice", "2026-11-20T09:00:00", "10.0.0.1", false),
                TestData.Attempt("alice", "2026-11-20T09:05:00", "10.0.0.1", false),
                TestData.Attempt("carol", "2026-11-20T08:00:00", "10.0.0.2", false)
            };
        }

        [TestMethod]
        public void SearchByUsername_IgnoresCase()
        {
            Assert.AreEqual(2, _service.SearchByUsername(Sample(), "ALICE").Count);
        }

        [TestMethod]
        public void SearchByIp_MatchesExactly()
        {
            Assert.AreEqual(1, _service.SearchByIp(Sample(), "10.0.0.2").Count);
            Assert.AreEqual(0, _service.SearchByIp(Sample(), "10.0.0").Count);
        }

        [TestMethod]
        public void SearchWithNoMatch_ReturnsEmptyList()
        {
            Assert.AreEqual(0, _service.SearchByUsername(Sample(), "nobody").Count);
        }

        [TestMethod]
        public void SortByUsername_OrdersAlphabetically()
        {
            List<LoginAttempt> sorted = _service.Sort(Sample(), SortCriteria.Username);

            Assert.AreEqual("alice", sorted.First().Username);
            Assert.AreEqual("carol", sorted.Last().Username);
        }

        [TestMethod]
        public void SortByDateTime_PutsEarliestFirst()
        {
            List<LoginAttempt> sorted = _service.Sort(Sample(), SortCriteria.DateTime);

            Assert.AreEqual("carol", sorted.First().Username);
        }

        [TestMethod]
        public void SortByFailedCount_PutsUserWithMostFailuresFirst()
        {
            List<LoginAttempt> sorted = _service.Sort(Sample(), SortCriteria.FailedCount);

            Assert.AreEqual("alice", sorted.First().Username);
            Assert.AreEqual("bob", sorted.Last().Username);
        }

        [TestMethod]
        public void Sort_DoesNotChangeTheOriginalList()
        {
            List<LoginAttempt> original = Sample();

            _service.Sort(original, SortCriteria.Username);

            Assert.AreEqual("bob", original.First().Username);
        }
    }

    [TestClass]
    public class InputValidatorTests
    {
        [TestMethod]
        public void IsValidIp_AcceptsRealAddress()
        {
            Assert.IsTrue(InputValidator.IsValidIP("192.168.1.10"));
        }

        [TestMethod]
        public void IsValidIp_RejectsBadValues()
        {
            Assert.IsFalse(InputValidator.IsValidIP("999.1.1.1"));
            Assert.IsFalse(InputValidator.IsValidIP("1"));
            Assert.IsFalse(InputValidator.IsValidIP(""));
            Assert.IsFalse(InputValidator.IsValidIP(null));
        }

        [TestMethod]
        public void ReadMenuChoice_KeepsAskingUntilInputIsValid()
        {
            TextReader original = Console.In;
            try
            {
                Console.SetIn(new StringReader("abc\n9\n0\n3\n"));

                int choice = InputValidator.ReadMenu(1, 6);

                Assert.AreEqual(3, choice);
            }
            finally
            {
                Console.SetIn(original);
            }
        }
    }
}