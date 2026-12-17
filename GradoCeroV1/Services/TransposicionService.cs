using System.Text.RegularExpressions;

namespace GradoCeroV1.Services;

public sealed class TransposicionService
{
    public enum TipoEscala
    {
        Mayor,
        MenorNatural,
        MenorArmonico,
        MenorMelodico,
        MenorCombinado
    }

    public sealed record Acorde(string Nombre, int Tonica, int[] Intervalos, string[] Notas);

    private sealed record Escala(int[] Intervalos, string[] Cualidades);

    private static readonly IReadOnlyDictionary<TipoEscala, Escala> Escalas =
        new Dictionary<TipoEscala, Escala>
        {
            [TipoEscala.Mayor] = new([0, 2, 4, 5, 7, 9, 11], ["M", "m", "m", "M", "M", "m", "dim"]),
            [TipoEscala.MenorNatural] = new([0, 2, 3, 5, 7, 8, 10], ["m", "dim", "M", "m", "m", "M", "M"]),
            [TipoEscala.MenorArmonico] = new([0, 2, 3, 5, 7, 8, 11], ["m", "dim", "aug", "m", "M", "M", "dim"]),
            [TipoEscala.MenorMelodico] = new([0, 2, 3, 5, 7, 9, 11], ["m", "m", "aug", "M", "M", "dim", "dim"]),
            [TipoEscala.MenorCombinado] = new([0, 2, 3, 5, 7, 8, 10], ["m", "dim", "M", "m", "M", "M", "M"])
        };

    private static readonly string[] NombresSostenidos = ["C", "C#", "D", "D#", "E", "F", "F#", "G", "G#", "A", "A#", "B"];
    private static readonly string[] NombresBemoles = ["C", "Db", "D", "Eb", "E", "F", "Gb", "G", "Ab", "A", "Bb", "B"];
    private static readonly IReadOnlyDictionary<string, int> Tonos = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
    {
        ["C"] = 0, ["B#"] = 0,
        ["C#"] = 1, ["Db"] = 1,
        ["D"] = 2,
        ["D#"] = 3, ["Eb"] = 3,
        ["E"] = 4, ["Fb"] = 4,
        ["F"] = 5, ["E#"] = 5,
        ["F#"] = 6, ["Gb"] = 6,
        ["G"] = 7,
        ["G#"] = 8, ["Ab"] = 8,
        ["A"] = 9,
        ["A#"] = 10, ["Bb"] = 10,
        ["B"] = 11, ["Cb"] = 11
    };

    private static readonly IReadOnlyDictionary<string, int[]> Voicings = new Dictionary<string, int[]>(StringComparer.OrdinalIgnoreCase)
    {
        ["M"] = [0, 4, 7], ["m"] = [0, 3, 7], ["5"] = [0, 7], ["dim"] = [0, 3, 6], ["aug"] = [0, 4, 8],
        ["7"] = [0, 4, 7, 10], ["maj7"] = [0, 4, 7, 11], ["m7"] = [0, 3, 7, 10], ["mMaj7"] = [0, 3, 7, 11],
        ["7#5"] = [0, 4, 8, 10], ["maj7#5"] = [0, 4, 8, 11],
        ["dim7"] = [0, 3, 6, 9], ["m7b5"] = [0, 3, 6, 10], ["6"] = [0, 4, 7, 9], ["m6"] = [0, 3, 7, 9],
        ["9"] = [0, 4, 7, 10, 14], ["maj9"] = [0, 4, 7, 11, 14], ["m9"] = [0, 3, 7, 10, 14],
        ["mMaj9"] = [0, 3, 7, 11, 14], ["add9"] = [0, 4, 7, 14], ["madd9"] = [0, 3, 7, 14],
        ["6/9"] = [0, 4, 7, 9, 14], ["m6/9"] = [0, 3, 7, 9, 14],
        ["sus2"] = [0, 2, 7], ["sus4"] = [0, 5, 7], ["7sus4"] = [0, 5, 7, 10],
        ["7b9"] = [0, 4, 7, 10, 13], ["7#9"] = [0, 4, 7, 10, 15], ["7#11"] = [0, 4, 7, 10, 18], ["7b13"] = [0, 4, 7, 10, 20],
        ["11"] = [0, 4, 7, 10, 14, 17], ["m11"] = [0, 3, 7, 10, 14, 17], ["13"] = [0, 4, 7, 10, 14, 17, 21]
    };

    public static readonly string[] TonosMayores = ["C", "Db", "D", "Eb", "E", "F", "F#", "G", "Ab", "A", "Bb", "B"];
    public static readonly string[] TonosMenores = ["Cm", "C#m", "Dm", "Ebm", "Em", "Fm", "F#m", "Gm", "G#m", "Am", "Bbm", "Bm"];

    public static TipoEscala ObtenerTipoEscala(string? modo) => modo switch
    {
        "MenorNatural" => TipoEscala.MenorNatural,
        "MenorMelodico" => TipoEscala.MenorMelodico,
        "MenorCombinado" => TipoEscala.MenorCombinado,
        "MenorArmonico" => TipoEscala.MenorArmonico,
        _ => TipoEscala.Mayor
    };

    public string[] ObtenerAcordes(string tono, TipoEscala tipo)
    {
        if (tono == "grados") return ["1", "2", "3", "4", "5", "6", "7"];
        if (!IntentarTonica(tono, out var tonica, out var preferirBemoles)) return ["1", "2", "3", "4", "5", "6", "7"];
        var escala = Escalas[tipo];
        return Enumerable.Range(0, 7)
            .Select(i => FormarAcorde(tonica + escala.Intervalos[i], escala.Cualidades[i], preferirBemoles))
            .ToArray();
    }

    public Acorde ResolverAcorde(string tono, TipoEscala tipo, string marcador)
    {
        var match = Regex.Match(marcador.Trim(), @"^(?<grado>[1-7])(?:(?::(?<calidad>[a-zA-Z0-9#b/]+))|(?<atajo>[Mm]))?$");
        if (!match.Success) return new(marcador, 0, [0, 4, 7], ["C", "E", "G"]);

        var grado = int.Parse(match.Groups["grado"].Value) - 1;
        var escala = Escalas[tipo];
        var rootOffset = escala.Intervalos[grado];
        var calidad = match.Groups["calidad"].Success ? match.Groups["calidad"].Value : match.Groups["atajo"].Value;
        var chordType = calidad switch
        {
            "M" => "M", "m" => "m", "5" => "5", "dim" => "dim", "aug" => "aug",
            "7" => "7", "maj7" => "maj7", "M7" => "maj7", "m7" => "m7", "mMaj7" => "mMaj7",
            "7#5" => "7#5", "maj7#5" => "maj7#5", "mMaj9" => "mMaj9",
            "dim7" => "dim7", "m7b5" => "m7b5", "6" => "6", "m6" => "m6",
            "9" => "9", "maj9" => "maj9", "M9" => "maj9", "m9" => "m9", "add9" => "add9", "madd9" => "madd9",
            "6/9" => "6/9", "m6/9" => "m6/9", "sus2" => "sus2", "sus4" => "sus4", "7sus4" => "7sus4",
            "7b9" => "7b9", "7#9" => "7#9", "7#11" => "7#11", "7b13" => "7b13", "11" => "11", "m11" => "m11", "13" => "13",
            "" => escala.Cualidades[grado],
            _ => escala.Cualidades[grado]
        };

        if (!IntentarTonica(tono, out var tonic, out var flats))
        {
            tonic = 0;
            flats = false;
        }

        var chordRoot = Mod12(tonic + rootOffset);
        var intervals = chordType == "add9"
            ? Voicings[escala.Cualidades[grado]].Append(14).ToArray()
            : Voicings.GetValueOrDefault(chordType, Voicings["M"]);
        var notes = intervals.Select(i => NombreNota(chordRoot + i, flats)).ToArray();
        var chordName = chordType switch
        {
            "M" => NombreNota(chordRoot, flats),
            "m" => NombreNota(chordRoot, flats) + "m",
            "5" => NombreNota(chordRoot, flats) + "5",
            "dim" => NombreNota(chordRoot, flats) + "dim",
            "aug" => NombreNota(chordRoot, flats) + "aug",
            "add9" => FormarAcorde(chordRoot, escala.Cualidades[grado], flats) + "add9",
            "madd9" => NombreNota(chordRoot, flats) + "madd9",
            _ => NombreNota(chordRoot, flats) + chordType
        };

        return new(chordName, chordRoot, intervals, notes);
    }

    public static bool EsMarcadorAcorde(string texto) => Regex.IsMatch(texto, @"^(?:[1-7](?::(?:M|m|5|dim|aug|7|maj7|M7|m7|mMaj7|7#5|maj7#5|dim7|m7b5|6|m6|9|maj9|M9|m9|mMaj9|add9|madd9|6/9|m6/9|sus2|sus4|7sus4|7b9|7#9|7#11|7b13|11|m11|13))?|[1-7][Mm])$");

    public string NombreTonica(string tono) => IntentarTonica(tono, out var pc, out var flats) ? NombreNota(pc, flats) : "C";

    private static string FormarAcorde(int root, string quality, bool flats) =>
        NombreNota(root, flats) + (quality == "M" ? "" : quality);

    private static string StripMinor(string tono) => tono.EndsWith('m') ? tono[..^1] : tono;

    private static bool IntentarTonica(string tono, out int pitch, out bool flats)
    {
        flats = tono.Contains('b');
        if (tono is "F#" or "C#" or "G#") flats = false;
        if (tono is "Cm" or "Dm" or "Fm" or "Gm" or "Bbm" or "Ebm" or "Abm" or "A#m") flats = true;
        return Tonos.TryGetValue(StripMinor(tono), out pitch);
    }

    private static string NombreNota(int pitch, bool flats) => (flats ? NombresBemoles : NombresSostenidos)[Mod12(pitch)];
    private static int Mod12(int value) => (value % 12 + 12) % 12;
}
