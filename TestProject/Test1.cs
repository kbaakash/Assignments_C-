using MaxAdjProductFinder;

namespace TestProject
{
    [TestClass]
    public sealed class Test1
    {
        [TestMethod]
        public void FindMaxAdjacentProduct_ValidInput_ReturnsCorrectResult()
        {
            // Arrange
            int[] input = { 1, 2, 3, 4, 5 }; // 2*3*4*5 = 120

            // Act
            int result = MaxAdjacentProductFinder.FindMaxAdjacentProduct(input);

            // Assert
            Assert.AreEqual(120, result);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void FindMaxAdjacentProduct_ArrayTooShort_ThrowsArgumentException()
        {
            // Arrange
            int[] input = { 1, 2, 3 }; // Less than 4 elements

            // Act
            MaxAdjacentProductFinder.FindMaxAdjacentProduct(input);
        }

    }
}
