using System.Collections.Generic;

public static class SeedData
{
    public static List<CelestialObject> Create() => new List<CelestialObject>
    {
        new CelestialObject {
            Key = "sun", SortOrder = 1, Name = "Sun", Type = "Star",
            Description = "The star at the centre of our Solar System, containing 99.86% of its mass. It is about 109 Earths wide and roughly 1.3 million Earths could fit inside it.",
            Diameter = "1,392,700 km", Mass = "1.989 x 10^30 kg", Distance = "149.6 million km from Earth",
            OrbitalPeriod = "~230 million years around the galactic centre",
            RotationPeriod = "~25 days (equator)", Temperature = "~5,500 C (surface)",
            DisplayMode = "Hologram", InitialScale = 1.3f, AppearDuration = 1.6f },

        new CelestialObject {
            Key = "mercury", SortOrder = 2, Name = "Mercury", Type = "Planet",
            Description = "The smallest planet and closest to the Sun, with almost no atmosphere and wild day-to-night temperature swings. It is only slightly wider than Earth's Moon.",
            Diameter = "4,879 km", Mass = "3.301 x 10^23 kg", Distance = "57.9 million km from Sun",
            OrbitalPeriod = "88 days", RotationPeriod = "58.6 days",
            Temperature = "167 C (average); -180 to 430 C (night to day)",
            DisplayMode = "Hologram", InitialScale = 0.7f, AppearDuration = 1.2f },

        new CelestialObject {
            Key = "venus", SortOrder = 3, Name = "Venus", Type = "Planet",
            Description = "The hottest planet, wrapped in a thick carbon dioxide atmosphere that traps heat. It spins backwards, so the Sun rises in the west. In size it is Earth's twin — about 95% of Earth's diameter.",
            Diameter = "12,104 km", Mass = "4.867 x 10^24 kg", Distance = "108.2 million km from Sun",
            OrbitalPeriod = "224.7 days", RotationPeriod = "243 days (retrograde)",
            Temperature = "464 C (surface average)",
            DisplayMode = "Hologram", InitialScale = 1.0f, AppearDuration = 1.2f },

        new CelestialObject {
            Key = "earth", SortOrder = 4, Name = "Earth", Type = "Planet",
            Description = "The only known planet to host life, with about 71% of its surface covered by water. It takes nearly 109 Earths lined up side by side to span the width of the Sun.",
            Diameter = "12,742 km", Mass = "5.972 x 10^24 kg", Distance = "149.6 million km from Sun",
            OrbitalPeriod = "365.25 days", RotationPeriod = "23 h 56 min", Temperature = "15 C (average)",
            DisplayMode = "Hologram", InitialScale = 1.0f, AppearDuration = 1.2f },

        new CelestialObject {
            Key = "moon", SortOrder = 5, Name = "Moon", Type = "Natural satellite",
            Description = "Earth's only natural satellite, tidally locked so we always see the same side. At its average distance from Earth, all seven other planets of the Solar System placed side by side would roughly fit in the gap.",
            Diameter = "3,475 km", Mass = "7.346 x 10^22 kg", Distance = "384,400 km from Earth",
            OrbitalPeriod = "27.3 days (around Earth)", RotationPeriod = "27.3 days (tidally locked)",
            Temperature = "-173 to 127 C (night to day)",
            DisplayMode = "Hologram", InitialScale = 0.6f, AppearDuration = 1.2f },

        new CelestialObject {
            Key = "mars", SortOrder = 6, Name = "Mars", Type = "Planet",
            Description = "The Red Planet, coloured by iron oxide dust and home to Olympus Mons, the tallest volcano in the Solar System. It is roughly half the diameter of Earth.",
            Diameter = "6,779 km", Mass = "6.417 x 10^23 kg", Distance = "227.9 million km from Sun",
            OrbitalPeriod = "687 days", RotationPeriod = "24 h 37 min", Temperature = "-65 C (average)",
            DisplayMode = "Hologram", InitialScale = 0.8f, AppearDuration = 1.2f },

        new CelestialObject {
            Key = "jupiter", SortOrder = 7, Name = "Jupiter", Type = "Planet (gas giant)",
            Description = "The largest planet, more than twice as massive as all other planets combined. It is about 11 Earths wide, and over 1,300 Earths could fit inside its volume.",
            Diameter = "142,984 km (equatorial)", Mass = "1.898 x 10^27 kg", Distance = "778.5 million km from Sun",
            OrbitalPeriod = "11.86 years", RotationPeriod = "9 h 56 min",
            Temperature = "-108 C (at 1 bar pressure)",
            DisplayMode = "Hologram", InitialScale = 1.2f, AppearDuration = 1.4f },

        new CelestialObject {
            Key = "saturn", SortOrder = 8, Name = "Saturn", Type = "Planet (gas giant)",
            Description = "Famous for its icy rings, Saturn is less dense than water. The planet itself is about 9.5 Earths wide, and over 760 Earths could fit inside it.",
            Diameter = "120,536 km (equatorial)", Mass = "5.683 x 10^26 kg", Distance = "1.434 billion km from Sun",
            OrbitalPeriod = "29.4 years", RotationPeriod = "~10.7 hours",
            Temperature = "-139 C (at 1 bar pressure)",
            DisplayMode = "Hologram", InitialScale = 1.2f, AppearDuration = 1.4f },

        new CelestialObject {
            Key = "uranus", SortOrder = 9, Name = "Uranus", Type = "Planet (ice giant)",
            Description = "An ice giant rotating on its side with a 98-degree tilt; methane gives it a pale blue-green colour. It is about 4 Earths wide.",
            Diameter = "51,118 km (equatorial)", Mass = "8.681 x 10^25 kg", Distance = "2.871 billion km from Sun",
            OrbitalPeriod = "84 years", RotationPeriod = "17 h 14 min (retrograde)",
            Temperature = "-197 C (at 1 bar pressure)",
            DisplayMode = "Hologram", InitialScale = 1.0f, AppearDuration = 1.3f },

        new CelestialObject {
            Key = "neptune", SortOrder = 10, Name = "Neptune", Type = "Planet (ice giant)",
            Description = "The most distant planet, with winds reaching about 2,000 km/h. Like Uranus, it is nearly 4 Earths wide, and about 57 Earths could fit inside it.",
            Diameter = "49,528 km (equatorial)", Mass = "1.024 x 10^26 kg", Distance = "4.495 billion km from Sun",
            OrbitalPeriod = "164.8 years", RotationPeriod = "16 h 6 min",
            Temperature = "-201 C (at 1 bar pressure)",
            DisplayMode = "Hologram", InitialScale = 1.0f, AppearDuration = 1.3f },

        new CelestialObject {
            Key = "spacesuit", SortOrder = 11, Name = "Spacesuit", Type = "Equipment",
            Description = "A wearable mini spacecraft supplying oxygen and pressure while protecting astronauts from vacuum, radiation and extreme temperatures. A full ISS-class NASA EMU suit weighs about 145 kg on Earth.",
            Diameter = "~1.8–2.0 m tall (human-sized)",
            Mass = "~145 kg (NASA EMU, ISS configuration)",
            Distance = "~400 km above Earth (ISS orbit)",
            OrbitalPeriod = "~90 min (with the ISS)",
            RotationPeriod = "-",
            Temperature = "-157 to 121 C (outside, shade to sunlight)",
            DisplayMode = "Hologram", InitialScale = 1.1f, AppearDuration = 1.2f },

        new CelestialObject {
            Key = "rocket", SortOrder = 12, Name = "Saturn V", Type = "Launch vehicle",
            Description = "The three-stage NASA rocket that carried Apollo astronauts to the Moon. Standing 110.6 m tall, it is taller than the Statue of Liberty (93 m) and Big Ben (96 m).",
            Diameter = "10.1 m (110.6 m tall)",
            Mass = "~2,965,000 kg (at launch)",
            Distance = "384,400 km (Apollo missions to the Moon)",
            OrbitalPeriod = "~3 days (flight to the Moon)",
            RotationPeriod = "-",
            Temperature = "Up to ~3,300 C (engine exhaust)",
            DisplayMode = "Hologram", InitialScale = 1.4f, AppearDuration = 1.2f },

        new CelestialObject {
            Key = "satellite", SortOrder = 13, Name = "Voyager 1", Type = "Space probe",
            Description = "A NASA deep-space probe launched in 1977 that crossed into interstellar space in 2012. On November 18, 2026 it reached 1 light-day from Earth — radio signals now take over 24 hours one way.",
            Diameter = "3.7 m (dish antenna)",
            Mass = "~722 kg (at launch)",
            Distance = "~25.9 billion km (1 light-day) from Earth",
            OrbitalPeriod = "Escaping the Solar System (~60,900 km/h)",
            RotationPeriod = "-",
            Temperature = "Interstellar space (~ -270 C outside)",
            DisplayMode = "Hologram", InitialScale = 0.9f, AppearDuration = 1.2f },

        new CelestialObject {
            Key = "black_hole", SortOrder = 14, Name = "Black hole", Type = "Astronomical object",
            Description = "A region where gravity is so strong that not even light can escape its event horizon. A black hole with the mass of the Sun would be only about 6 km wide.",
            Diameter = "~6 km (for 1 solar mass event horizon)",
            Mass = "From a few to billions of solar masses",
            Distance = "~26,000 light-years (nearest supermassive, Sgr A*)",
            OrbitalPeriod = "-",
            RotationPeriod = "Can spin up to near the speed of light",
            Temperature = "Extremely cold (Hawking radiation)",
            DisplayMode = "Hologram", InitialScale = 1.2f, AppearDuration = 1.6f },

        new CelestialObject {
            Key = "supernova", SortOrder = 15, Name = "Supernova", Type = "Stellar event",
            Description = "The explosion of a massive star at the end of its life. For a short time it can outshine an entire galaxy of billions of stars and scatter heavy elements across space.",
            Diameter = "Expands to several light-years (remnant)",
            Mass = "Stars over ~8 solar masses",
            Distance = "Typically thousands to millions of light-years away",
            OrbitalPeriod = "-",
            RotationPeriod = "-",
            Temperature = "Millions to billions of C (core collapse / shockwave)",
            DisplayMode = "Hologram", InitialScale = 15f, AppearDuration = 3f },

        new CelestialObject {
            Key = "galaxy", SortOrder = 16, Name = "Milky Way", Type = "Barred spiral galaxy",
            Description = "Our home galaxy, containing 100 to 400 billion stars bound by gravity. Even travelling at the speed of light, crossing it from edge to edge would take about 100,000 years.",
            Diameter = "~100,000 light-years",
            Mass = "~1.5 trillion solar masses (incl. dark matter)",
            Distance = "Sun is ~26,000 light-years from the centre",
            OrbitalPeriod = "~230 million years (Sun's orbit)",
            RotationPeriod = "~220–360 million years (spiral pattern)",
            Temperature = "-",
            DisplayMode = "Hologram", InitialScale = 2f, AppearDuration = 1.6f },

        new CelestialObject {
            Key = "andromeda_collision", SortOrder = 17, Name = "Galaxy collision", Type = "Galaxy event",
            Description = "In about 4-5 billion years the Milky Way and the Andromeda galaxy are expected to merge. Despite billions of stars, they are so far apart that individual star collisions will be extremely rare.",
            Diameter = "~100,000–150,000 light-years (each galaxy)",
            Mass = "~2–3 trillion solar masses (combined)",
            Distance = "2.5 million light-years",
            OrbitalPeriod = "Merger expected in ~4–5 billion years",
            RotationPeriod = "-",
            Temperature = "-",
            DisplayMode = "Hologram", InitialScale = 3f, AppearDuration = 3f },
    };
}