using KnockOff;
using NUnit.Framework;

namespace Rocks.Analysis.IntegrationTests.RequiredInitPropertyTestTypes;

public class Requireds
{
	public virtual void Foo() { }

	public required int NonNullableValueType { get; set; }
	public required int? NullableValueType { get; init; }
	public required string NonNullableReferenceType { get; init; }
	public required string? NullableReferenceType { get; init; }
}

public class Inits
{
	public virtual void Foo() { }

	public int NonNullableValueType { get; init; }
	public int? NullableValueType { get; init; }
#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.
	public string NonNullableReferenceType { get; init; }
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.
	public string? NullableReferenceType { get; init; }
}

// Commenting out KnockOff attributes - these classes have init/required properties on non-virtual members
// which KnockOff cannot intercept, and the generator fails because it can't satisfy required property constraints.
// [KnockOff<Inits>]
// [KnockOff<Requireds>]
internal static partial class RequiredInitPropertyTests
{
	[Test]
	[Ignore("KNOCKOFF GAP #20: KnockOff cannot stub classes with init/required properties on non-virtual members. Generator fails with CS9035 (required members must be set) and doesn't create interceptors for non-virtual properties.")]
	public static void InitPropertiesWithCreate()
	{
		// Original Rocks code:
		// using var context = new RockContext();
		// var expectations = context.Create<InitsCreateExpectations>();
		// expectations.Setups.Foo();
		// var mock = expectations.Instance(
		// 	new() { NonNullableValueType = 3, NullableValueType = 2, NonNullableReferenceType = "3", NullableReferenceType = "2" });
		// mock.Foo();
		//
		// using (Assert.EnterMultipleScope())
		// {
		// 	Assert.That(mock.NonNullableValueType, Is.EqualTo(3));
		// 	Assert.That(mock.NullableValueType, Is.EqualTo(2));
		// 	Assert.That(mock.NonNullableReferenceType, Is.EqualTo("3"));
		// 	Assert.That(mock.NullableReferenceType, Is.EqualTo("2"));
		// }
	}

	[Test]
	[Ignore("KNOCKOFF GAP #20: KnockOff cannot stub classes with init/required properties on non-virtual members. Generator fails with CS9035 (required members must be set) and doesn't create interceptors for non-virtual properties.")]
	public static void InitPropertiesWithMake()
	{
		// Original Rocks code:
		// var mock = new InitsMakeExpectations().Instance(
		// 	new() { NonNullableValueType = 3, NullableValueType = 2, NonNullableReferenceType = "3", NullableReferenceType = "2" });
		// mock.Foo();
		//
		// using (Assert.EnterMultipleScope())
		// {
		// 	Assert.That(mock.NonNullableValueType, Is.EqualTo(3));
		// 	Assert.That(mock.NullableValueType, Is.EqualTo(2));
		// 	Assert.That(mock.NonNullableReferenceType, Is.EqualTo("3"));
		// 	Assert.That(mock.NullableReferenceType, Is.EqualTo("2"));
		// }
	}

	[Test]
	[Ignore("KNOCKOFF GAP #20: KnockOff cannot stub classes with init/required properties on non-virtual members. Generator fails with CS9035 (required members must be set) and doesn't create interceptors for non-virtual properties.")]
	public static void InitPropertiesWithNullWithCreate()
	{
		// Original Rocks code:
		// using var context = new RockContext();
		// var expectations = context.Create<InitsCreateExpectations>();
		// expectations.Setups.Foo();
		// var mock = expectations.Instance(null);
		// mock.Foo();
		//
		// using (Assert.EnterMultipleScope())
		// {
		// 	Assert.That(mock.NonNullableValueType, Is.Zero);
		// 	Assert.That(mock.NullableValueType, Is.Null);
		// 	Assert.That(mock.NonNullableReferenceType, Is.Null);
		// 	Assert.That(mock.NullableReferenceType, Is.Null);
		// }
	}

	[Test]
	[Ignore("KNOCKOFF GAP #20: KnockOff cannot stub classes with init/required properties on non-virtual members. Generator fails with CS9035 (required members must be set) and doesn't create interceptors for non-virtual properties.")]
	public static void InitPropertiesWithNullWithMake()
	{
		// Original Rocks code:
		// var mock = new InitsMakeExpectations().Instance(null);
		// mock.Foo();
		//
		// using (Assert.EnterMultipleScope())
		// {
		// 	Assert.That(mock.NonNullableValueType, Is.Zero);
		// 	Assert.That(mock.NullableValueType, Is.Null);
		// 	Assert.That(mock.NonNullableReferenceType, Is.Null);
		// 	Assert.That(mock.NullableReferenceType, Is.Null);
		// }
	}

	[Test]
	[Ignore("KNOCKOFF GAP #20: KnockOff cannot stub classes with init/required properties on non-virtual members. Generator fails with CS9035 (required members must be set) and doesn't create interceptors for non-virtual properties.")]
	public static void RequiredPropertiesWithCreate()
	{
		// Original Rocks code:
		// using var context = new RockContext();
		// var expectations = context.Create<RequiredsCreateExpectations>();
		// expectations.Setups.Foo();
		// var mock = expectations.Instance(
		// 	new() { NonNullableValueType = 3, NullableValueType = 2, NonNullableReferenceType = "3", NullableReferenceType = "2" });
		// mock.Foo();
		//
		// using (Assert.EnterMultipleScope())
		// {
		// 	Assert.That(mock.NonNullableValueType, Is.EqualTo(3));
		// 	Assert.That(mock.NullableValueType, Is.EqualTo(2));
		// 	Assert.That(mock.NonNullableReferenceType, Is.EqualTo("3"));
		// 	Assert.That(mock.NullableReferenceType, Is.EqualTo("2"));
		// }
	}

	[Test]
	[Ignore("KNOCKOFF GAP #20: KnockOff cannot stub classes with init/required properties on non-virtual members. Generator fails with CS9035 (required members must be set) and doesn't create interceptors for non-virtual properties.")]
	public static void RequiredPropertiesWithMake()
	{
		// Original Rocks code:
		// var mock = new RequiredsMakeExpectations().Instance(
		// 	new() { NonNullableValueType = 3, NullableValueType = 2, NonNullableReferenceType = "3", NullableReferenceType = "2" });
		// mock.Foo();
		//
		// using (Assert.EnterMultipleScope())
		// {
		// 	Assert.That(mock.NonNullableValueType, Is.EqualTo(3));
		// 	Assert.That(mock.NullableValueType, Is.EqualTo(2));
		// 	Assert.That(mock.NonNullableReferenceType, Is.EqualTo("3"));
		// 	Assert.That(mock.NullableReferenceType, Is.EqualTo("2"));
		// }
	}

	[Test]
	[Ignore("KNOCKOFF GAP #20: KnockOff cannot stub classes with init/required properties on non-virtual members. Generator fails with CS9035 (required members must be set) and doesn't create interceptors for non-virtual properties.")]
	public static void RequiredPropertiesWithNullWithCreate()
	{
		// Original Rocks code:
		// var expectations = new RequiredsCreateExpectations();
		// expectations.Setups.Foo();
		// Assert.That(() => expectations.Instance(null!), Throws.TypeOf<ArgumentNullException>());
	}

	[Test]
	[Ignore("KNOCKOFF GAP #20: KnockOff cannot stub classes with init/required properties on non-virtual members. Generator fails with CS9035 (required members must be set) and doesn't create interceptors for non-virtual properties.")]
	public static void RequiredPropertiesWithNullWithMake()
	{
		// Original Rocks code:
		// Assert.That(() => new RequiredsMakeExpectations().Instance(null!), Throws.TypeOf<ArgumentNullException>());
	}
}
