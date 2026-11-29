
using System;
using Xunit;
using WebGoatCore.Models;

namespace WebGoat.NET.Tests
{
    public class QuantityTests
    {
        // Unit test 1 - Negativ værdi
        [Fact]
        public void Quantity_NegativeValue_ThrowsException()
        {
            // Arrange
            int value = -1;

            // Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(
                () => new Quantity(value)
            );
        }

        /*
         * Formålet med denne unit test er at verificere, at vores
         * domæneprimitiv Quantity håndhæver sin objektinvariant.
         *
         * Arrange: Vi definerer et ugyldigt vareantal på -1.
         * Act: Vi forsøger at oprette et Quantity-objekt med værdien.
         * Assert: Vi kontrollerer med Assert.Throws, at constructoren
         * kaster en ArgumentOutOfRangeException.
         *
         * Testen består, hvis den forventede exception kastes.
         * Testen fejler, hvis værdien accepteres, eller hvis der
         * kastes en anden type exception.
         *
         * Testen verificerer, at det testede negative vareantal
         * afvises, hvilket understøtter vores sikkerhedsforanstaltning
         * mod MF6 og beskytter ordrens dataintegritet.
         */


        // Unit test 2 - Minimumsværdi
        [Fact]
        public void Quantity_MinimumValue_IsAccepted()
        {
            // Arrange
            int value = 1;

            // Act
            Quantity quantity = new Quantity(value);

            // Assert
            Assert.Equal(value, quantity.Value);
        }

        /*
         * Formålet med denne unit test er at verificere, at
         * Quantity accepterer den laveste tilladte værdi.
         *
         * Arrange: Vi definerer et gyldigt vareantal på 1.
         * Act: Vi opretter et Quantity-objekt med værdien.
         * Assert: Vi kontrollerer med Assert.Equal, at objektets
         * faktiske værdi svarer til den forventede værdi.
         *
         * Testen består, hvis objektets værdi er 1.
         * Testen fejler, hvis værdien er anderledes,
         * eller hvis constructoren kaster en exception.
         *
         * Testen anvender Boundary Value Analysis ved at teste
         * den nedre grænse af vores objektinvariant.
         *
         * Testen verificerer, at vores sikkerhedsforanstaltning
         * mod MF6 tillader legitim funktionalitet i BT3
         * ved den testede grænseværdi.
         */


        // Unit test 3 - Maksimumsværdi
        [Fact]
        public void Quantity_MaximumValue_IsAccepted()
        {
            // Arrange
            int value = 1000;

            // Act
            Quantity quantity = new Quantity(value);

            // Assert
            Assert.Equal(value, quantity.Value);
        }

        /*
         * Formålet med denne unit test er at verificere, at
         * Quantity accepterer den højeste tilladte værdi.
         *
         * Arrange: Vi definerer et gyldigt vareantal på 1000.
         * Act: Vi opretter et Quantity-objekt med værdien.
         * Assert: Vi kontrollerer med Assert.Equal, at objektets
         * faktiske værdi er 1000.
         *
         * Testen består, hvis objektets værdi er 1000.
         * Testen fejler, hvis værdien er anderledes,
         * eller hvis constructoren kaster en exception.
         *
         * Testen anvender Boundary Value Analysis ved at teste
         * den øvre grænse af vores objektinvariant.
         *
         * Testen verificerer, at sikkerhedsforanstaltningen
         * ikke afviser legitim funktionalitet ved maksimumsværdien.
         */


        // Unit test 4 - Værdien nul
        [Fact]
        public void Quantity_ZeroValue_ThrowsException()
        {
            // Arrange
            int value = 0;

            // Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(
                () => new Quantity(value)
            );
        }

        /*
         * Formålet med denne unit test er at verificere, at
         * Quantity afviser et vareantal på 0.
         *
         * Arrange: Vi definerer et ugyldigt vareantal på 0.
         * Act: Vi forsøger at oprette et Quantity-objekt med værdien.
         * Assert: Vi kontrollerer, at constructoren kaster
         * en ArgumentOutOfRangeException.
         *
         * Testen består, hvis den forventede exception kastes.
         * Testen fejler, hvis værdien accepteres, eller hvis der
         * kastes en anden type exception.
         *
         * Testen anvender Boundary Value Analysis ved at teste
         * værdien umiddelbart under den nedre grænse.
         *
         * Testen verificerer, at objektinvarianten håndhæves
         * ved den nedre ugyldige grænseværdi.
         */


        // Unit test 5 - Over maksimumsværdien
        [Fact]
        public void Quantity_AboveMaximum_ThrowsException()
        {
            // Arrange
            int value = 1001;

            // Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(
                () => new Quantity(value)
            );
        }

        /*
         * Formålet med denne unit test er at verificere, at
         * Quantity afviser værdier over maksimumsgrænsen.
         *
         * Arrange: Vi definerer et ugyldigt vareantal på 1001.
         * Act: Vi forsøger at oprette et Quantity-objekt med værdien.
         * Assert: Vi kontrollerer, at constructoren kaster
         * en ArgumentOutOfRangeException.
         *
         * Testen består, hvis den forventede exception kastes.
         * Testen fejler, hvis værdien accepteres, eller hvis der
         * kastes en anden type exception.
         *
         * Testen anvender Boundary Value Analysis ved at teste
         * værdien umiddelbart over den øvre grænse.
         *
         * Testen verificerer, at vores sikkerhedsforanstaltning
         * mod MF6 håndhæver maksimumsgrænsen for det testede input.
         */


        // Unit test 6 - Gyldig addition
        [Fact]
        public void Quantity_AddValidValues_ReturnsCorrectQuantity()
        {
            // Arrange
            Quantity firstQuantity = new Quantity(500);
            Quantity secondQuantity = new Quantity(500);
            int expected = 1000;

            // Act
            Quantity result = firstQuantity.Add(secondQuantity);

            // Assert
            Assert.Equal(expected, result.Value);
        }

        /*
         * Formålet med denne unit test er at verificere, at
         * Add-metoden kan sammenlægge to gyldige vareantal,
         * når resultatet er inden for objektinvarianten.
         *
         * Arrange: Vi opretter to Quantity-objekter med værdien
         * 500 og definerer det forventede resultat som 1000.
         *
         * Act: Vi anvender Add-metoden til at sammenlægge
         * de to Quantity-objekter.
         *
         * Assert: Vi kontrollerer med Assert.Equal, at
         * resultatets faktiske værdi er 1000.
         *
         * Testen består, hvis resultatet er 1000.
         * Testen fejler, hvis resultatet er anderledes,
         * eller hvis der kastes en exception.
         *
         * Testen verificerer, at legitim sammenlægning af
         * vareantal fortsat fungerer efter implementeringen
         * af vores sikkerhedsforanstaltning mod MF6.
         *
         * Testen verificerer samtidig, at Add-metoden accepterer
         * et resultat ved objektinvariantens øvre grænse.
         */


        // Unit test 7 - Ugyldig addition
        [Fact]
        public void Quantity_AddAboveMaximum_ThrowsException()
        {
            // Arrange
            Quantity firstQuantity = new Quantity(1000);
            Quantity secondQuantity = new Quantity(1);

            // Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(
                () => firstQuantity.Add(secondQuantity)
            );
        }

        /*
         * Formålet med denne unit test er at verificere, at
         * Add-metoden ikke kan skabe et Quantity-objekt,
         * der overskrider objektinvariantens maksimumsgrænse.
         *
         * Arrange: Vi opretter to gyldige Quantity-objekter
         * med værdierne 1000 og 1.
         *
         * Act: Vi forsøger at sammenlægge de to objekter
         * ved hjælp af Add-metoden.
         *
         * Assert: Vi kontrollerer, at operationen resulterer
         * i en ArgumentOutOfRangeException.
         *
         * Selvom begge objekter individuelt er gyldige,
         * vil resultatet af additionen være 1001.
         *
         * Add-metoden forsøger at oprette et nyt Quantity-objekt
         * med resultatet. Constructoren afviser værdien,
         * fordi den overskrider maksimumsgrænsen.
         *
         * Testen består, hvis den forventede exception kastes.
         * Testen fejler, hvis resultatet accepteres, eller hvis
         * der kastes en anden type exception.
         *
         * Testen verificerer, at objektinvarianten også
         * håndhæves ved sammenlægning af vareantal.
         *
         * Dette understøtter vores sikkerhedsforanstaltning
         * mod MF6 ved at forhindre, at gentagne tilføjelser
         * kan overskride det maksimalt tilladte vareantal.
         */
    }
}
