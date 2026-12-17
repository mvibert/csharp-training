using Microsoft.Extensions.Time.Testing;
using Services;

namespace CSharpTraining.Tests.Services;

public class ExpirationServiceTests
{
	[Fact]
	public void EstExpiree_10MinutesApres_RetourneFalse()
	{
		// Arrange
		var fakeTimeProvider = new FakeTimeProvider();
		var creationTime = fakeTimeProvider.GetUtcNow();
		var expirationService = new ExpirationService(fakeTimeProvider);

		// Advance time by 10 minutes
        fakeTimeProvider.Advance(TimeSpan.FromMinutes(10));

		// Act
		var estExpiree = expirationService.EstExpiree(creationTime);

		// Assert
		Assert.False(estExpiree);
	}

	[Fact]
	public void EstExpiree_31MinutesApres_RetourneTrue()
	{
		// Arrange
		var fakeTimeProvider = new FakeTimeProvider();
		var creationTime = fakeTimeProvider.GetUtcNow();
		var expirationService = new ExpirationService(fakeTimeProvider);

		// Advance time by 31 minutes
        fakeTimeProvider.Advance(TimeSpan.FromMinutes(31));

		// Act
		var estExpiree = expirationService.EstExpiree(creationTime);

		// Assert
		Assert.True(estExpiree);
	}

	[Fact]
	public void EstExpiree_30MinutesApres_RetourneFalse()
	{
		// Arrange
		var fakeTimeProvider = new FakeTimeProvider();
		var creationTime = fakeTimeProvider.GetUtcNow();
		var expirationService = new ExpirationService(fakeTimeProvider);

		// Advance time by 30 minutes
        fakeTimeProvider.Advance(TimeSpan.FromMinutes(30));

		// Act
		var estExpiree = expirationService.EstExpiree(creationTime);

		// Assert
		Assert.False(estExpiree);
	}

	[Theory]
    [InlineData(10, false)]
	[InlineData(31, true)]
	[InlineData(30, false)]
	public void EstExpiree_SelonMinutesEcoulees_RetourneAttendu(int minutes, bool expected)
	{
		// Arrange
		var fakeTimeProvider = new FakeTimeProvider();
		var creationTime = fakeTimeProvider.GetUtcNow();
		var expirationService = new ExpirationService(fakeTimeProvider);

		// Advance time by minutes provided
        fakeTimeProvider.Advance(TimeSpan.FromMinutes(minutes));

		// Act
		var estExpiree = expirationService.EstExpiree(creationTime);

		// Assert
		Assert.Equal(expected, estExpiree);
	}

	[Theory]
    [InlineData(10, 20)]
	[InlineData(31, -1)]
	[InlineData(30, 0)]
	public void GetDureeRestantePourUniteFournie_SelonMinutesEcoulees_RetourneAttendu(int minutes, int expected)
	{
		// Arrange
		var fakeTimeProvider = new FakeTimeProvider();
		var creationTime = fakeTimeProvider.GetUtcNow();
		var expirationService = new ExpirationService(fakeTimeProvider);

		// Advance time by minutes provided
        fakeTimeProvider.Advance(TimeSpan.FromMinutes(minutes));

		// Act
		var dureeRestante = expirationService.GetDureeRestantePourUniteFournie(creationTime, 1);

		// Assert
		Assert.Equal(expected, dureeRestante);
	}

	[Fact]
	public void GetDureeRestantePourUniteFournie_DivideByZeroException_RetourneException()
	{
		// Arrange
		var fakeTimeProvider = new FakeTimeProvider();
		var expirationService = new ExpirationService(fakeTimeProvider);
		var creationTime = fakeTimeProvider.GetUtcNow();

		// Act & Assert
		Assert.Throws<DivideByZeroException>(() => expirationService.GetDureeRestantePourUniteFournie(creationTime, 0));
	}

}
