using System;
using NUnit.Framework;
using Study.LabWork1.Features.Task1;

namespace Study.LabWork1.UnitTests.Features.Task1
{
    [TestFixture]
    internal class RationalNumberTests
    {
        #region Тесты конструктора

        [Test]
        public void Constructor_ZeroDenominator_ThrowsException()
        {
            Assert.Throws<DivideByZeroException>(() => new RationalNumber(1, 0));
        }

        [Test]
        public void Constructor_ReducibleFraction_ReducesAutomatically()
        {
            var number = new RationalNumber(5, 10);

            Assert.That(number.Numerator, Is.EqualTo(1));
            Assert.That(number.Denominator, Is.EqualTo(2));
        }

        [Test]
        public void Constructor_NegativeDenominator_MovesSignToNumerator()
        {
            var number = new RationalNumber(3, -9);

            Assert.That(number.Numerator, Is.EqualTo(-1));
            Assert.That(number.Denominator, Is.EqualTo(3));
        }

        [Test]
        public void Constructor_TwoNegativeParts_ReturnsPositiveFraction()
        {
            var number = new RationalNumber(-4, -8);

            Assert.That(number.Numerator, Is.EqualTo(1));
            Assert.That(number.Denominator, Is.EqualTo(2));
        }

        [Test]
        public void Constructor_ZeroNumerator_NormalizesDenominatorToOne()
        {
            var number = new RationalNumber(0, 7);

            Assert.That(number.Numerator, Is.EqualTo(0));
            Assert.That(number.Denominator, Is.EqualTo(1));
        }

        #endregion

        #region Тесты ToString

        [Test]
        public void ToString_Fraction_ReturnsFractionFormat()
        {
            var number = new RationalNumber(2, 3);

            Assert.That(number.ToString(), Is.EqualTo("2/3"));
        }

        [Test]
        public void ToString_WholeNumber_ReturnsOnlyNumerator()
        {
            var number = new RationalNumber(10, 2);

            Assert.That(number.ToString(), Is.EqualTo("5"));
        }

        [Test]
        public void ToString_NegativeFraction_ReturnsSingleMinusSign()
        {
            var number = new RationalNumber(2, -6);

            Assert.That(number.ToString(), Is.EqualTo("-1/3"));
        }

        #endregion

        #region Тесты арифметических операторов

        [Test]
        public void Operator_Addition_ReturnsReducedSum()
        {
            var first = new RationalNumber(1, 2);
            var second = new RationalNumber(1, 3);

            var result = first + second;

            Assert.That(result, Is.EqualTo(new RationalNumber(5, 6)));
        }

        [Test]
        public void Operator_Subtraction_ReturnsReducedDifference()
        {
            var first = new RationalNumber(3, 4);
            var second = new RationalNumber(1, 2);

            var result = first - second;

            Assert.That(result, Is.EqualTo(new RationalNumber(1, 4)));
        }

        [Test]
        public void Operator_Multiplication_ReturnsReducedProduct()
        {
            var first = new RationalNumber(2, 3);
            var second = new RationalNumber(9, 4);

            var result = first * second;

            Assert.That(result, Is.EqualTo(new RationalNumber(3, 2)));
        }

        [Test]
        public void Operator_Division_ReturnsReducedQuotient()
        {
            var first = new RationalNumber(2, 3);
            var second = new RationalNumber(4, 5);

            var result = first / second;

            Assert.That(result, Is.EqualTo(new RationalNumber(5, 6)));
        }

        [Test]
        public void Operator_DivisionByZeroRational_ThrowsException()
        {
            var first = new RationalNumber(2, 3);
            var second = new RationalNumber(0, 1);

            Assert.Throws<DivideByZeroException>(() => _ = first / second);
        }

        [Test]
        public void Operator_UnaryMinus_ChangesSign()
        {
            var number = new RationalNumber(2, 3);

            var result = -number;

            Assert.That(result, Is.EqualTo(new RationalNumber(-2, 3)));
        }

        #endregion

        #region Тесты операторов сравнения

        [Test]
        public void Operator_Equals_ComparesReducedValues()
        {
            var first = new RationalNumber(1, 2);
            var second = new RationalNumber(2, 4);

            Assert.That(first == second, Is.True);
            Assert.That(first.Equals(second), Is.True);
        }

        [Test]
        public void Operator_NotEquals_ComparesReducedValues()
        {
            var first = new RationalNumber(1, 2);
            var second = new RationalNumber(2, 3);

            Assert.That(first != second, Is.True);
            Assert.That(first == second, Is.False);
        }

        [Test]
        public void Operator_LessThan_WorksCorrectly()
        {
            var first = new RationalNumber(-1, 3);
            var second = new RationalNumber(1, 4);

            Assert.That(first < second, Is.True);
        }

        [Test]
        public void Operator_LessThanOrEqual_WorksCorrectly()
        {
            var first = new RationalNumber(2, 4);
            var second = new RationalNumber(1, 2);

            Assert.That(first <= second, Is.True);
        }

        [Test]
        public void Operator_GreaterThan_WorksCorrectly()
        {
            var first = new RationalNumber(5, 6);
            var second = new RationalNumber(3, 4);

            Assert.That(first > second, Is.True);
        }

        [Test]
        public void Operator_GreaterThanOrEqual_WorksCorrectly()
        {
            var first = new RationalNumber(9, 3);
            var second = new RationalNumber(3, 1);

            Assert.That(first >= second, Is.True);
        }

        #endregion
    }
}
