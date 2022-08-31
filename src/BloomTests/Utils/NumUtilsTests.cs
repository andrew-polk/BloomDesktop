
using Bloom.Utils;
using NUnit.Framework;

namespace BloomTests.Utils
{
	[TestFixture]
	class NumUtilsTests
	{
		[TestCase(0)]
		[TestCase(2)]
		[TestCase(22)]
		public void GuaranteeEven_IsEvenInput_ReturnsInput(int input)
		{
			Assert.That(NumUtils.GuaranteeEven(input, useCeiling: false), Is.EqualTo(input));
			Assert.That(NumUtils.GuaranteeEven(input, useCeiling: true), Is.EqualTo(input));
		}

		[TestCase(1)]
		[TestCase(3)]
		[TestCase(201)]
		public void GuaranteeEven_IsOddInput_ReturnsInputMinusOne(int input)
		{
			Assert.That(NumUtils.GuaranteeEven(input, useCeiling: false), Is.EqualTo(input - 1));
		}

		[TestCase(1)]
		[TestCase(3)]
		[TestCase(201)]
		public void GuaranteeEven_IsOddInputAndUseCeilingTrue_ReturnsInputPlusOne(int input)
		{
			Assert.That(NumUtils.GuaranteeEven(input, useCeiling: true), Is.EqualTo(input + 1));
		}
	}
}
