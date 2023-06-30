namespace BuildingBlocks.Test.InfrastructureTests.ExtensionsManager;

using BuildingBlocks.Infrastructure.ExtensionsManager;
using Xunit;

public class DateTimeExtensionsTests
{
    private DateTime _mockDateTime;

    public DateTimeExtensionsTests()
    {
        _mockDateTime = new DateTime();
    }

    [Fact]
    public void IsValid_ValidDateTime_ReturnsTrue()
    {
        // Arrange
        var dateTime = new DateTime(2023, 6, 30);

        // Act
        var result = dateTime.IsValid();

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void IsValid_InvalidDateTime_ReturnsFalse()
    {
        // Arrange
        var dateTime = new DateTime(1000, 1, 1);

        // Act
        var result = dateTime.IsValid();

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void IsWeekend_WeekendDateTime_ReturnsTrue()
    {
        // Arrange
        var dateTime = new DateTime(2023, 7, 1); // Saturday

        // Act
        var result = dateTime.IsWeekend();

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void IsWeekend_WeekdayDateTime_ReturnsFalse()
    {
        // Arrange
        var dateTime = new DateTime(2023, 7, 3); // Monday

        // Act
        var result = dateTime.IsWeekend();

        // Assert
        Assert.False(result);
    }

    //[Fact]
    //public void ToDateFormat_ValidDateTime_ReturnsFormattedString()
    //{
    //    // Arrange
    //    var dateTime = new DateTime(2023, 6, 30);

    //    // Act
    //    var result = dateTime.ToDateFormat();

    //    // Assert
    //    Assert.Equal("2023/06/30", result);
    //}

    [Fact]
    public void ToZeroFilled_ValidDateTime_ReturnsFormattedString()
    {
        // Arrange
        var dateTime = new DateTime(2023, 6, 30);

        // Act
        var result = dateTime.ToZeroFilled();

        // Assert
        Assert.Equal("2023/06/30", result);
    }

    [Fact]
    public void ToHourMinTime_ValidDateTime_ReturnsFormattedString()
    {
        // Arrange
        var dateTime = new DateTime(2023, 6, 30, 10, 30, 0);

        // Act
        var result = dateTime.ToHourMinTime();

        // Assert
        Assert.Equal("10:30", result);
    }

    [Fact]
    public void ToMySqlDate_ValidDateTime_ReturnsFormattedString()
    {
        // Arrange
        var dateTime = new DateTime(2023, 6, 30);

        // Act
        var result = dateTime.ToMySqlDate();

        // Assert
        Assert.Equal("2023-06-30", result);
    }

    [Fact]
    public void ToDateAndTimeAt_ValidDateTime_ReturnsFormattedString()
    {
        // Arrange
        var dateTime = new DateTime(2023, 6, 30, 15, 45, 30);

        // Act
        var result = dateTime.ToDateAndTimeAt();

        // Assert
        Assert.Equal("30 June 2023 @ 15:45:30", result);
    }

    [Fact]
    public void ToDateAndTime_ValidDateTime_ReturnsFormattedString()
    {
        // Arrange
        var dateTime = new DateTime(2023, 6, 30, 15, 45, 30);

        // Act
        var result = dateTime.ToDateAndTime();

        // Assert
        Assert.Equal("30 June 2023 15:45:30", result);
    }

    //[Fact]
    //public void ToPdfDateAndTime_ValidDateTime_ReturnsFormattedString()
    //{
    //    // Arrange
    //    var dateTime = new DateTime(2023, 6, 30, 15, 45, 30);

    //    // Act
    //    var result = dateTime.ToPdfDateAndTime();

    //    // Assert
    //    Assert.Equal("June 30, 2023  03:45 PM", result);
    //}

    [Fact]
    public void ToExternalIntegrationDateAndTime_ValidDateTime_ReturnsFormattedString()
    {
        // Arrange
        var dateTime = new DateTime(2023, 6, 30, 15, 45, 30);

        // Act
        var result = dateTime.ToExternalIntegrationDateAndTime();

        // Assert
        Assert.Equal("2023-06-30 15:45", result);
    }


    [Fact]
    public void ToAccountingReportFormat_ValidDateTime_ReturnsFormattedString()
    {
        // Arrange
        var dateTime = new DateTime(2023, 6, 30);

        // Act
        var result = dateTime.ToAccountingReportFormat();

        // Assert
        Assert.Equal("06.30.23", result);
    }

    //[Fact]
    //public void ToDateAndFullTime_ValidDateTime_ReturnsFormattedString()
    //{
    //    // Arrange
    //    var dateTime = new DateTime(2023, 6, 30, 15, 45, 30);

    //    // Act
    //    var result = dateTime.ToDateAndFullTime();

    //    // Assert
    //    Assert.Equal("June 30, 2023 03:45:30", result);
    //}

    [Fact]
    public void ToHourMinute_ValidDateTime_ReturnsFormattedString()
    {
        // Arrange
        var dateTime = new DateTime(2023, 6, 30, 15, 45, 30);

        // Act
        var result = dateTime.ToHourMinute();

        // Assert
        Assert.Equal("15:45", result);
    }

    [Fact]
    public void ToHourMinuteWithAMPM_ValidDateTime_ReturnsFormattedString()
    {
        // Arrange
        var dateTime = new DateTime(2023, 6, 30, 15, 45, 30);

        // Act
        var result = dateTime.ToHourMinuteWithAMPM();

        // Assert
        Assert.Equal("03:45 PM", result);
    }

    [Fact]
    public void ToANSIDate_ValidDateTime_ReturnsFormattedString()
    {
        // Arrange
        var dateTime = new DateTime(2023, 6, 30);

        // Act
        var result = dateTime.ToANSIDate();

        // Assert
        Assert.Equal("06302023", result);
    }

    [Fact]
    public void ToEndOfDay_ValidDateTime_ReturnsEndOfDayDateTime()
    {
        // Arrange
        var dateTime = new DateTime(2023, 6, 30, 10, 30, 0);

        // Act
        var result = dateTime.ToEndOfDay();

        // Assert
        Assert.Equal(new DateTime(2023, 6, 30, 23, 59, 59, 999), result);
    }

    [Fact]
    public void ToDateAndTimeWithNoSeconds_ValidDateTime_ReturnsFormattedDateTime()
    {
        // Arrange
        var dateTime = new DateTime(2023, 6, 30, 10, 30, 45);

        // Act
        var result = dateTime.ToDateAndTimeWithNoSeconds();

        // Assert
        Assert.Equal(new DateTime(2023, 6, 30, 10, 30, 0), result);
    }

    [Fact]
    public void ToFileNameString_ValidDateTimeAndMinutes_ReturnsFormattedString()
    {
        // Arrange
        var dateTime = new DateTime(2023, 6, 30, 10, 30, 0);
        var minutes = 15;

        // Act
        var result = dateTime.ToFileNameString(minutes);

        // Assert
        Assert.Equal("20230630104500", result);
    }

    // Existing test methods...

    [Fact]
    public void IsAtMidnight_ValidDateTimeAtMidnight_ReturnsTrue()
    {
        // Arrange
        var dateTime = new DateTime(2023, 6, 30, 0, 0, 0, 0);

        // Act
        var result = dateTime.IsAtMidnight();

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void IsAtMidnight_ValidDateTimeNotAtMidnight_ReturnsFalse()
    {
        // Arrange
        var dateTime = new DateTime(2023, 6, 30, 10, 30, 0, 0);

        // Act
        var result = dateTime.IsAtMidnight();

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void ToMMddyyyy_ValidDateTime_ReturnsFormattedString()
    {
        // Arrange
        var dateTime = new DateTime(2023, 6, 30);

        // Act
        var result = dateTime.ToMMddyyyy();

        // Assert
        Assert.Equal("06/30/2023", result);
    }

    [Fact]
    public void ToMMddyy_ValidDateTime_ReturnsFormattedString()
    {
        // Arrange
        var dateTime = new DateTime(2023, 6, 30);

        // Act
        var result = dateTime.ToMMddyy();

        // Assert
        Assert.Equal("06/30/23", result);
    }

}
