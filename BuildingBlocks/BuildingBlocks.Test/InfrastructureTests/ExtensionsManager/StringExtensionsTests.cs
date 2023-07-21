using Microsoft.AspNetCore.Routing;

namespace BuildingBlocks.Test.InfrastructureTests.ExtensionsManager;

public class StringExtensionsTests
{
    [Fact]
    public void ToTitleCase_Should_ReturnTitleCaseString()
    {
        // Arrange
        string input = "hello world";

        // Act
        string result = input.ToTitleCase();

        // Assert
        Assert.Equal("Hello World", result);
    }

    [Fact]
    public void ToTitleCaseWithAcronyms_Should_ReturnTitleCaseWithAcronyms()
    {
        // Arrange
        string input = "usa is a country";

        // Act
        string result = input.ToTitleCaseWithAcronyms();

        // Assert
        Assert.Equal("Usa Is A Country", result);
    }

    [Fact]
    public void ToLastNameTitleCase_Should_ReturnLastNameTitleCaseWithSuffixUpperCase()
    {
        // Arrange
        string input = "john smith jr";

        // Act
        string result = input.ToLastNameTitleCase();

        // Assert
        Assert.Equal("John Smith JR", result);
    }

    [Fact]
    public void ToDecimalOnly_Should_ReturnStringWithOnlyDecimalCharacters()
    {
        // Arrange
        string input = "123.45abc";

        // Act
        string result = input.ToDecimalOnly();

        // Assert
        Assert.Equal("123.45", result);
    }

    [Fact]
    public void ToDigitsOnly_Should_ReturnStringWithOnlyDigitCharacters()
    {
        // Arrange
        string input = "123abc456";

        // Act
        string result = input.ToDigitsOnly();

        // Assert
        Assert.Equal("123456", result);
    }

    [Fact]
    public void IsDigitsOnly_Should_ReturnTrueForDigitsOnlyString()
    {
        // Arrange
        string input = "123456";

        // Act
        bool result = input.IsDigitsOnly();

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void IsDigitsOnly_Should_ReturnFalseForNonDigitsOnlyString()
    {
        // Arrange
        string input = "123abc456";

        // Act
        bool result = input.IsDigitsOnly();

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void ToUpperCase_Should_ReturnStringInUpperCase()
    {
        // Arrange
        string input = "hello world";

        // Act
        string result = input.ToUpperCase();

        // Assert
        Assert.Equal("HELLO WORLD", result);
    }

    [Fact]
    public void ToLowerCase_Should_ReturnStringInLowerCase()
    {
        // Arrange
        string input = "Hello World";

        // Act
        string result = input.ToLowerCase();

        // Assert
        Assert.Equal("hello world", result);
    }

    [Fact]
    public void ToInitial_Should_AddPeriodAtTheEndOfStringIfNotPresent()
    {
        // Arrange
        string input = "Hello World";

        // Act
        string result = input.ToInitial();

        // Assert
        Assert.Equal("HELLO WORLD.", result);
    }

    [Fact]
    public void ToInitialName_Should_GenerateInitialName()
    {
        // Arrange
        string input = "John Doe";

        // Act
        string result = input.ToInitialName();

        // Assert
        Assert.Equal("JD", result);
    }

    [Fact]
    public void ToPhone_Should_FormatPhoneNumber()
    {
        // Arrange
        string input = "1234567890";

        // Act
        string result = input.ToPhone();

        // Assert
        Assert.Equal("(123) 456-7890", result);
    }

    [Fact]
    public void HasValue_Should_ReturnTrueForNonNullString()
    {
        // Arrange
        string input = "Hello";

        // Act
        bool result = input.HasValue();

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void HasValue_Should_ReturnFalseForNullOrEmptyString()
    {
        // Arrange
        string input = "";

        // Act
        bool result = input.HasValue();

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void IsBoolean_Should_ReturnTrueForValidBooleanString()
    {
        // Arrange
        string input = "True";

        // Act
        bool result = input.IsBoolean();

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void IsBoolean_Should_ReturnFalseForInvalidBooleanString()
    {
        // Arrange
        string input = "Hello";

        // Act
        bool result = input.IsBoolean();

        // Assert
        Assert.False(result);
    }

    // Existing tests for ToTitleCase, ToTitleCaseWithAcronyms, ToLastNameTitleCase, ToDecimalOnly,
    // ToDigitsOnly, IsDigitsOnly, ToUpperCase, ToLowerCase, ToInitial, ToInitialName, ToPhone, HasValue,
    // IsBoolean are retained and not shown here for brevity.

    [Fact]
    public void ToBoolean_Should_ReturnBooleanValue()
    {
        // Arrange
        string input1 = "True";
        string input2 = "1";
        string input3 = "false";
        string input4 = "0";
        string input5 = "invalid";

        // Act
        bool result1 = input1.ToBoolean();
        bool result2 = input2.ToBoolean();
        bool result3 = input3.ToBoolean();
        bool result4 = input4.ToBoolean();
        bool result5 = input5.ToBoolean();

        // Assert
        Assert.True(result1);
        Assert.True(result2);
        Assert.False(result3);
        Assert.False(result4);
        Assert.False(result5);
    }

    [Fact]
    public void ReplaceAt_Should_ReturnStringWithReplacedCharacterAtSpecifiedIndex()
    {
        // Arrange
        string input = "Hello, World!";
        int index = 5;
        char newChar = '-';

        // Act
        string result = input.ReplaceAt(index, newChar);

        // Assert
        Assert.Equal("Hello- World!", result);
    }

    [Fact]
    public void RemoveAt_Should_ReturnStringWithCharacterRemovedAtSpecifiedIndex()
    {
        // Arrange
        string input = "Hello, World!";
        int index = 5;

        // Act
        string result = input.RemoveAt(index);

        // Assert
        Assert.Equal("Hello World!", result);
    }

    [Fact]
    public void GuidTryParse_Should_ParseGuidFromString()
    {
        // Arrange
        string validGuidString = "d30ad4c0-14b8-4f06-9bd5-3db0893f2ec6";
        string invalidGuidString = "invalid-guid";

        // Act
        bool isValidGuid = validGuidString.GuidTryParse(out Guid validGuid);
        bool isInvalidGuid = invalidGuidString.GuidTryParse(out Guid invalidGuid);

        // Assert
        Assert.True(isValidGuid);
        Assert.False(isInvalidGuid);
        Assert.Equal(new Guid(validGuidString), validGuid);
        Assert.Equal(Guid.Empty, invalidGuid);
    }

    [Fact]
    public void EnumTryParse_Should_ParseEnumFromString()
    {
        // Arrange
        string validEnumString = "Sunday";
        string invalidEnumString = "invalid-day";

        // Act
        bool isValidEnum = validEnumString.EnumTryParse(out DayOfWeek validDay);
        bool isInvalidEnum = invalidEnumString.EnumTryParse(out DayOfWeek invalidDay);

        // Assert
        Assert.True(isValidEnum);
        Assert.False(isInvalidEnum);
        Assert.Equal(DayOfWeek.Sunday, validDay);
        Assert.Equal(default(DayOfWeek), invalidDay);
    }

    [Fact]
    public void IsGuid_Should_CheckIfStringIsGuid()
    {
        // Arrange
        string validGuidString = "d30ad4c0-14b8-4f06-9bd5-3db0893f2ec6";
        string invalidGuidString = "invalid-guid";

        // Act
        bool isValidGuid = validGuidString.IsGuid();
        bool isInvalidGuid = invalidGuidString.IsGuid();

        // Assert
        Assert.True(isValidGuid);
        Assert.False(isInvalidGuid);
    }

    [Fact]
    public void ToCurrency_Should_ConvertStringToDoubleCurrency()
    {
        // Arrange
        string input = "$123.45";

        // Act
        double result = input.ToCurrency();

        // Assert
        Assert.Equal(123.45, result);
    }

    [Fact]
    public void ToDecimalCurrency_Should_ConvertStringToDecimalCurrency()
    {
        // Arrange
        string input = "$123.45";

        // Act
        decimal result = input.ToDecimalCurrency();

        // Assert
        Assert.Equal(123.45m, result);
    }

    [Fact]
    public void ToCurrencyFormat_Should_FormatDoubleCurrency()
    {
        // Arrange
        double amount = 123.45;

        // Act
        string result = amount.ToCurrencyFormat();

        // Assert
        Assert.Equal("$123.45", result);
    }

    [Fact]
    public void ToDecimalCurrencyFormat_Should_FormatDecimalCurrency()
    {
        // Arrange
        decimal amount = 123.45m;

        // Act
        string result = amount.ToCurrencyFormat();

        // Assert
        Assert.Equal("$123.45", result);
    }

    [Fact]
    public void ToCurrencyFormat_String_Should_FormatStringToDoubleCurrency()
    {
        // Arrange
        string input = "123.45";

        // Act
        string result = input.ToCurrencyFormat();

        // Assert
        Assert.Equal("$123.45", result);
    }

    [Fact]
    public void ToInteger_Should_ConvertStringToInteger()
    {
        // Arrange
        string input = "42";

        // Act
        int result = input.ToInteger();

        // Assert
        Assert.Equal(42, result);
    }

    [Fact]
    public void ToIntegerAfterNonDigitStrip_Should_ConvertStringToIntegerAfterRemovingNonDigits()
    {
        // Arrange
        string input = "a123b456";

        // Act
        int result = input.ToIntegerAfterNonDigitStrip();

        // Assert
        Assert.Equal(123456, result);
    }

    [Fact]
    public void ToUlong_Should_ConvertStringToUlong()
    {
        // Arrange
        string input = "1234567890";

        // Act
        ulong result = input.ToUlong();

        // Assert
        Assert.Equal(1234567890UL, result);
    }

    [Fact]
    public void IsInteger_Should_CheckIfStringIsInteger()
    {
        // Arrange
        string validIntegerString = "123";
        string invalidIntegerString = "123abc";

        // Act
        bool isValidInteger = validIntegerString.IsInteger();
        bool isInvalidInteger = invalidIntegerString.IsInteger();

        // Assert
        Assert.True(isValidInteger);
        Assert.False(isInvalidInteger);
    }

    // Existing tests and the additional tests from the previous response are retained.

    [Fact]
    public void IsLong_Should_CheckIfStringIsLong()
    {
        // Arrange
        string validLongString = "12345678901234";
        string invalidLongString = "invalid-long";

        // Act
        bool isValidLong = validLongString.IsLong();
        bool isInvalidLong = invalidLongString.IsLong();

        // Assert
        Assert.True(isValidLong);
        Assert.False(isInvalidLong);
    }

    [Fact]
    public void IsPhone_Should_CheckIfStringIsPhoneNumber()
    {
        // Arrange
        string validPhone = "1234567890";
        string invalidPhone = "invalid-phone";

        // Act
        bool isValidPhone = validPhone.IsPhone();
        bool isInvalidPhone = invalidPhone.IsPhone();

        // Assert
        Assert.True(isValidPhone);
        Assert.False(isInvalidPhone);
    }

    [Fact]
    public void IsSSN_Should_CheckIfStringIsSSN()
    {
        // Arrange
        string validSSN = "123456789";
        string invalidSSN = "invalid-ssn";

        // Act
        bool isValidSSN = validSSN.IsSSN();
        bool isInvalidSSN = invalidSSN.IsSSN();

        // Assert
        Assert.True(isValidSSN);
        Assert.False(isInvalidSSN);
    }

    [Fact]
    public void IsEmptyOrSSN_Should_CheckIfStringIsEmptyOrSSN()
    {
        // Arrange
        string emptyString = "";
        string validSSN = "123456789";

        // Act
        bool isEmptyOrSSN1 = emptyString.IsEmptyOrSSN();
        bool isEmptyOrSSN2 = validSSN.IsEmptyOrSSN();

        // Assert
        Assert.True(isEmptyOrSSN1);
        Assert.True(isEmptyOrSSN2);
    }

    [Fact]
    public void IsValidDate_Should_CheckIfStringIsValidDate()
    {
        // Arrange
        string validDate = "2023-07-21";
        string invalidDate = "invalid-date";

        // Act
        bool isValidDate = validDate.IsValidDate();
        bool isInvalidDate = invalidDate.IsValidDate();

        // Assert
        Assert.True(isValidDate);
        Assert.False(isInvalidDate);
    }

    [Fact]
    public void IsZipCode_Should_CheckIfStringIsZipCode()
    {
        // Arrange
        string validZipCode1 = "12345";
        string validZipCode2 = "12345-6789";
        string invalidZipCode = "invalid-zip";

        // Act
        bool isValidZipCode1 = validZipCode1.IsZipCode();
        bool isValidZipCode2 = validZipCode2.IsZipCode();
        bool isInvalidZipCode = invalidZipCode.IsZipCode();

        // Assert
        Assert.True(isValidZipCode1);
        Assert.True(isValidZipCode2);
        Assert.False(isInvalidZipCode);
    }

    [Fact]
    public void IsValidDateAndNotMin_Should_CheckIfStringIsValidDateAndNotMinValue()
    {
        // Arrange
        string validDate = "2023-07-21";
        string minValueDate = DateTime.MinValue.ToString();

        // Act
        bool isValidDate = validDate.IsValidDateAndNotMin();
        bool isMinValueDate = minValueDate.IsValidDateAndNotMin();

        // Assert
        Assert.True(isValidDate);
        Assert.False(isMinValueDate);
    }

    [Fact]
    public void IsValidPHPDate_Should_CheckIfStringIsValidPHPDate()
    {
        // Arrange
        string validPHPDate = "20230721";
        string invalidPHPDate1 = "202307210";
        string invalidPHPDate2 = "invalid-date";

        // Act
        bool isValidPHPDate = validPHPDate.IsValidPHPDate();
        bool isInvalidPHPDate1 = invalidPHPDate1.IsValidPHPDate();
        bool isInvalidPHPDate2 = invalidPHPDate2.IsValidPHPDate();

        // Assert
        Assert.True(isValidPHPDate);
        Assert.False(isInvalidPHPDate1);
        Assert.False(isInvalidPHPDate2);
    }

    [Fact]
    public void ToFloat_Should_ConvertStringToFloat()
    {
        // Arrange
        string input = "123.45";

        // Act
        float result = input.ToFloat();

        // Assert
        Assert.Equal(123.45f, result);
    }


    // Existing tests and the additional tests from the previous responses are retained.

    [Fact]
    public void ToDouble_Should_ConvertStringToDouble()
    {
        // Arrange
        string input = "123.45";

        // Act
        double result = input.ToDouble();

        // Assert
        Assert.Equal(123.45, result);
    }

    [Fact]
    public void ToDoubleAfterNonDigitStrip_Should_ConvertStringToDoubleAfterNonDigitStrip()
    {
        // Arrange
        string input1 = "12abc.45def";
        string input2 = "invalid-double";

        // Act
        double result1 = input1.ToDoubleAfterNonDigitStrip();
        double result2 = input2.ToDoubleAfterNonDigitStrip();

        // Assert
        Assert.Equal(1245, result1);
        Assert.Equal(0, result2);
    }

    [Fact]
    public void ToDoubleAfterNonDigitStripDecimal_Should_ConvertStringToDoubleAfterNonDigitStripDecimal()
    {
        // Arrange
        string input1 = "12abc.45def";
        string input2 = "123.45";

        // Act
        double result1 = input1.ToDoubleAfterNonDigitStripDecimal();
        double result2 = input2.ToDoubleAfterNonDigitStripDecimal();

        // Assert
        Assert.Equal(1245, result1);
        Assert.Equal(12345, result2);
    }

    [Fact]
    public void IsDouble_Should_CheckIfStringIsDouble()
    {
        // Arrange
        string validDouble = "123.45";
        string invalidDouble = "invalid-double";

        // Act
        bool isValidDouble = validDouble.IsDouble();
        bool isInvalidDouble = invalidDouble.IsDouble();

        // Assert
        Assert.True(isValidDouble);
        Assert.False(isInvalidDouble);
    }

    [Fact]
    public void ToSafeDouble_Should_ConvertStringToDoubleOrDefault()
    {
        // Arrange
        string validDouble = "123.45";
        string invalidDouble = "invalid-double";

        // Act
        double result1 = validDouble.ToSafeDouble();
        double result2 = invalidDouble.ToSafeDouble();

        // Assert
        Assert.Equal(123.45, result1);
        Assert.Equal(0, result2);
    }

    [Fact]
    public void ToDateTime_Should_ConvertStringToDateTime()
    {
        // Arrange
        string input = "2023-07-21";

        // Act
        DateTime result = input.ToDateTime();

        // Assert
        Assert.Equal(new DateTime(2023, 07, 21), result);
    }

    [Fact]
    public void ToSafeDateTime_Should_ConvertStringToDateTimeOrDefault()
    {
        // Arrange
        string validDateTime = "2023-07-21";
        string invalidDateTime = "invalid-date-time";

        // Act
        DateTime result1 = validDateTime.ToSafeDateTime();
        DateTime result2 = invalidDateTime.ToSafeDateTime();

        // Assert
        Assert.Equal(new DateTime(2023, 07, 21), result1);
        Assert.Equal(DateTime.MinValue, result2);
    }

    [Fact]
    public void ToDateTimePHP_Should_ConvertStringToDateTimePHP()
    {
        // Arrange
        string input = "20230721";

        // Act
        DateTime result = input.ToDateTimePHP();

        // Assert
        Assert.Equal(new DateTime(2023, 07, 21), result);
    }

    [Fact]
    public void IsDate_Should_CheckIfStringIsDateTime()
    {
        // Arrange
        string validDateTime = "2023-07-21";
        string invalidDateTime = "invalid-date-time";

        // Act
        bool isValidDateTime = validDateTime.IsDate();
        bool isInvalidDateTime = invalidDateTime.IsDate();

        // Assert
        Assert.True(isValidDateTime);
        Assert.False(isInvalidDateTime);
    }

    [Fact]
    public void ToDateTimeString_Should_ConvertStringToFormattedDateString()
    {
        // Arrange
        string input = "20230721";

        // Act
        string result = input.ToDateTimeString();

        // Assert
        Assert.Equal("2023/07/21", result);
    }

    [Fact]
    public void ToMySqlDate_Should_ConvertStringToMySqlDate()
    {
        // Arrange
        string input = "2023-07-21";

        // Act
        DateTime result = input.ToMySqlDate();

        // Assert
        Assert.Equal(new DateTime(2023, 07, 21), result);
    }

    [Fact]
    public void ToOrderedDate_Should_ConvertStringToOrderedDate()
    {
        // Arrange
        string input = "2023-07-21";

        // Act
        string result = input.ToOrderedDate();

        // Assert
        Assert.Equal("2023/07/21", result);
    }


    [Fact]
    public void ToList_Should_ConvertStringToListOfIntegers()
    {
        // Arrange
        string input = "1,2,3";

        // Act
        List<int> result = input.ToList();

        // Assert
        Assert.Equal(3, result.Count);
        Assert.Equal(1, result[0]);
        Assert.Equal(2, result[1]);
        Assert.Equal(3, result[2]);
    }

    [Fact]
    public void ToGuid_Should_ConvertStringToGuid()
    {
        // Arrange
        string input = "550e8400-e29b-41d4-a716-446655440000";

        // Act
        Guid result = input.ToGuid();

        // Assert
        Assert.Equal(new Guid("550e8400-e29b-41d4-a716-446655440000"), result);
    }

    [Fact]
    public void ToGuids_Should_ConvertStringToGuidsList()
    {
        // Arrange
        string input = "550e8400-e29b-41d4-a716-446655440000,220e8400-e29b-41d4-a716-446655440000";

        // Act
        List<Guid> result = input.ToGuids();

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Equal(new Guid("550e8400-e29b-41d4-a716-446655440000"), result[0]);
        Assert.Equal(new Guid("220e8400-e29b-41d4-a716-446655440000"), result[1]);
    }

}
