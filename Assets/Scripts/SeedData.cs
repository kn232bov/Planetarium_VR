using System.Collections.Generic;

public static class SeedData
{
    public static List<CelestialObject> Create() => new List<CelestialObject>
    {
        new CelestialObject {
            Key = "sun", SortOrder = 1, Name = "Sun", Type = "Star",
            Description = "The star at the centre of our Solar System. It contains 99.86% of the system's mass.",
            Diameter = "1,392,700 km", Mass = "1.989 x 10^30 kg", Distance = "149.6 million km from Earth",
            OrbitalPeriod = "~230 million years around the galactic centre",
            RotationPeriod = "~25 days (equator)", Temperature = "~5,500 C (surface)",
            DisplayMode = "Hologram", InitialScale = 1.3f, AppearDuration = 1.6f },

        new CelestialObject {
            Key = "mercury", SortOrder = 2, Name = "Mercury", Type = "Planet",
            Description = "The smallest planet and the closest to the Sun. It has almost no atmosphere, so temperatures swing wildly between day and night.",
            Diameter = "4,879 km", Mass = "3.301 x 10^23 kg", Distance = "57.9 million km from Sun",
            OrbitalPeriod = "88 days", RotationPeriod = "58.6 days",
            Temperature = "167 C (average); -180 to 430 C (night to day)",
            DisplayMode = "Hologram", InitialScale = 0.7f, AppearDuration = 1.2f },

        new CelestialObject {
            Key = "venus", SortOrder = 3, Name = "Venus", Type = "Planet",
            Description = "The hottest planet, wrapped in a thick carbon dioxide atmosphere that traps heat. It spins backwards, so the Sun rises in the west.",
            Diameter = "12,104 km", Mass = "4.867 x 10^24 kg", Distance = "108.2 million km from Sun",
            OrbitalPeriod = "224.7 days", RotationPeriod = "243 days (retrograde)",
            Temperature = "464 C (surface average)",
            DisplayMode = "Hologram", InitialScale = 1.0f, AppearDuration = 1.2f },

        new CelestialObject {
            Key = "earth", SortOrder = 4, Name = "Earth", Type = "Planet",
            Description = "The only known planet to host life. About 71% of its surface is covered by water.",
            Diameter = "12,742 km", Mass = "5.972 x 10^24 kg", Distance = "149.6 million km from Sun",
            OrbitalPeriod = "365.25 days", RotationPeriod = "23 h 56 min", Temperature = "15 C (average)",
            DisplayMode = "Hologram", InitialScale = 1.0f, AppearDuration = 1.2f },

        new CelestialObject {
            Key = "moon", SortOrder = 5, Name = "Moon", Type = "Natural satellite",
            Description = "Earth's only natural satellite. It is tidally locked, so the same side always faces Earth. Its gravity drives the ocean tides.",
            Diameter = "3,475 km", Mass = "7.346 x 10^22 kg", Distance = "384,400 km from Earth",
            OrbitalPeriod = "27.3 days (around Earth)", RotationPeriod = "27.3 days (tidally locked)",
            Temperature = "-173 to 127 C (night to day)",
            DisplayMode = "Hologram", InitialScale = 0.6f, AppearDuration = 1.2f },

        new CelestialObject {
            Key = "mars", SortOrder = 6, Name = "Mars", Type = "Planet",
            Description = "The Red Planet. Its colour comes from iron oxide dust. It hosts Olympus Mons, the tallest volcano in the Solar System.",
            Diameter = "6,779 km", Mass = "6.417 x 10^23 kg", Distance = "227.9 million km from Sun",
            OrbitalPeriod = "687 days", RotationPeriod = "24 h 37 min", Temperature = "-65 C (average)",
            DisplayMode = "Hologram", InitialScale = 0.8f, AppearDuration = 1.2f },

        new CelestialObject {
            Key = "jupiter", SortOrder = 7, Name = "Jupiter", Type = "Planet (gas giant)",
            Description = "The largest planet. Its mass is more than twice that of all other planets combined. Its Great Red Spot is a giant storm that has lasted for centuries.",
            Diameter = "142,984 km (equatorial)", Mass = "1.898 x 10^27 kg", Distance = "778.5 million km from Sun",
            OrbitalPeriod = "11.86 years", RotationPeriod = "9 h 56 min",
            Temperature = "-108 C (at 1 bar pressure)",
            DisplayMode = "Hologram", InitialScale = 1.2f, AppearDuration = 1.4f },

        new CelestialObject {
            Key = "saturn", SortOrder = 8, Name = "Saturn", Type = "Planet (gas giant)",
            Description = "Famous for its spectacular rings made mostly of water ice. It is the least dense planet in the Solar System, less dense than water.",
            Diameter = "120,536 km (equatorial)", Mass = "5.683 x 10^26 kg", Distance = "1.434 billion km from Sun",
            OrbitalPeriod = "29.4 years", RotationPeriod = "~10.7 hours",
            Temperature = "-139 C (at 1 bar pressure)",
            DisplayMode = "Hologram", InitialScale = 1.2f, AppearDuration = 1.4f },

        new CelestialObject {
            Key = "uranus", SortOrder = 9, Name = "Uranus", Type = "Planet (ice giant)",
            Description = "An ice giant that rotates on its side, tilted about 98 degrees. Methane in its atmosphere gives it a pale blue-green colour.",
            Diameter = "51,118 km (equatorial)", Mass = "8.681 x 10^25 kg", Distance = "2.871 billion km from Sun",
            OrbitalPeriod = "84 years", RotationPeriod = "17 h 14 min (retrograde)",
            Temperature = "-197 C (at 1 bar pressure)",
            DisplayMode = "Hologram", InitialScale = 1.0f, AppearDuration = 1.3f },

        new CelestialObject {
            Key = "neptune", SortOrder = 10, Name = "Neptune", Type = "Planet (ice giant)",
            Description = "The most distant planet. It has the fastest winds in the Solar System, reaching about 2,000 km/h.",
            Diameter = "49,528 km (equatorial)", Mass = "1.024 x 10^26 kg", Distance = "4.495 billion km from Sun",
            OrbitalPeriod = "164.8 years", RotationPeriod = "16 h 6 min",
            Temperature = "-201 C (at 1 bar pressure)",
            DisplayMode = "Hologram", InitialScale = 1.0f, AppearDuration = 1.3f },

        new CelestialObject {
            Key = "spacesuit", SortOrder = 11, Name = "Spacesuit", Type = "Equipment",
            Description = "A wearable mini spacecraft. It supplies oxygen and pressure and protects an astronaut from vacuum, radiation and extreme temperatures.",
            Diameter = "-", Mass = "-", Distance = "-", OrbitalPeriod = "-", RotationPeriod = "-",
            Temperature = "-157 to 121 C (outside, shade to sunlight)",
            DisplayMode = "Hologram", InitialScale = 1.1f, AppearDuration = 1.2f },

        new CelestialObject {
            Key = "rocket", SortOrder = 12, Name = "Rocket", Type = "Launch vehicle",
            Description = "A vehicle that lifts payloads into space by burning propellant and expelling hot gas. It must reach about 7.8 km/s to stay in low Earth orbit.",
            Diameter = "-", Mass = "-", Distance = "-", OrbitalPeriod = "-", RotationPeriod = "-", Temperature = "-",
            DisplayMode = "Hologram", InitialScale = 1.4f, AppearDuration = 1.2f },

        new CelestialObject {
            Key = "satellite", SortOrder = 13, Name = "Satellite", Type = "Spacecraft",
            Description = "An object that orbits a larger body. Artificial satellites provide communication, navigation, weather forecasts and Earth observation.",
            Diameter = "-", Mass = "-", Distance = "~400 to 2,000 km above Earth (low orbit)",
            OrbitalPeriod = "~90 min (low Earth orbit)", RotationPeriod = "-", Temperature = "-",
            DisplayMode = "Hologram", InitialScale = 0.9f, AppearDuration = 1.2f },

        new CelestialObject {
            Key = "black_hole", SortOrder = 14, Name = "Black hole", Type = "Astronomical object",
            Description = "A region where gravity is so strong that not even light can escape from inside its event horizon. Most black holes form when massive stars collapse.",
            Diameter = "-", Mass = "From a few to billions of solar masses",
            Distance = "-", OrbitalPeriod = "-", RotationPeriod = "-", Temperature = "-",
            DisplayMode = "Hologram", InitialScale = 1.2f, AppearDuration = 1.6f },

        new CelestialObject {
            Key = "supernova", SortOrder = 15, Name = "Supernova", Type = "Stellar event",
            Description = "The explosion of a massive star at the end of its life. It can briefly outshine a whole galaxy and spreads heavy elements through space.",
            Diameter = "-", Mass = "-", Distance = "-", OrbitalPeriod = "-", RotationPeriod = "-", Temperature = "-",
            DisplayMode = "Hologram", InitialScale = 1.2f, AppearDuration = 1.6f },

        new CelestialObject {
            Key = "galaxy", SortOrder = 16, Name = "Galaxy", Type = "Galaxy",
            Description = "A vast system of stars, gas, dust and dark matter bound by gravity. Our Milky Way is a barred spiral galaxy with 100 to 400 billion stars.",
            Diameter = "~100,000 light-years (Milky Way)", Mass = "-",
            Distance = "Sun is ~26,000 light-years from the centre",
            OrbitalPeriod = "~230 million years (Sun's orbit)", RotationPeriod = "-", Temperature = "-",
            DisplayMode = "Hologram", InitialScale = 1.3f, AppearDuration = 1.6f },

        new CelestialObject {
            Key = "andromeda_collision", SortOrder = 17, Name = "Milky Way - Andromeda collision", Type = "Galaxy event",
            Description = "In about 4-5 billion years the Milky Way and the Andromeda galaxy are expected to merge.",
            Diameter = "~100,000 light-years (each)", Mass = "-", Distance = "2.5 million light-years",
            OrbitalPeriod = "-", RotationPeriod = "-", Temperature = "-",
            DisplayMode = "Immersive", InitialScale = 1f, AppearDuration = 3f },
    };
}