using NUnit.Framework;

namespace Library.Tests
{
    [TestFixture]
    public class Tests
    {
        [Test]
        public void LinearSearch_FindsExistingBook()
        {
            Program.AddBook(1001, "Уникальная книга");
            int result = Program.LinearSearch("Уникальная книга");
            Assert.That(result, Is.Not.EqualTo(-1));
        }

        [Test]
        public void LinearSearch_ReturnsMinusOne_ForMissingBook()
        {
            int result = Program.LinearSearch("Нет такой книги");
            Assert.That(result, Is.EqualTo(-1));
        }

        [Test]
        public void SortAndBinarySearch_WorksCorrectly()
        {
            Program.AddBook(2001, "Яблоко");
            Program.AddBook(2002, "Апельсин");
            Program.AddBook(2003, "Банан");
            Program.SortByTitle();
            int result = Program.BinarySearch("Банан");
            Assert.That(result, Is.Not.EqualTo(-1));
        }

        [Test]
        public void IssueBook_DoesNotThrow_WhenBookExists()
        {
            Program.AddBook(3001, "Книга для выдачи");
            Assert.DoesNotThrow(() => Program.IssueBook(3001));
        }

        [Test]
        public void IssueBook_Twice_DoesNotCrash()
        {
            Program.AddBook(4001, "Книга для двойной выдачи");
            Program.IssueBook(4001);
            Assert.DoesNotThrow(() => Program.IssueBook(4001));
        }

        [Test]
        public void IssueBook_UnknownId_DoesNotCrash()
        {
            Assert.DoesNotThrow(() => Program.IssueBook(9999));
        }
    }
}