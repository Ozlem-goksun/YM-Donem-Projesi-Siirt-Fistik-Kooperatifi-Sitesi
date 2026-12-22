// Sunum sitesindeki UML ve veritabanı diyagramlarının verisini (sunum/model.js) koddan üretir.
// Çalıştırma (proje kökünden):
//   dotnet run --project araclar/ModelCikar -p:GenerateDocumentationFile=true -- sunum/model.js
// GenerateDocumentationFile, sınıf açıklamalarının (/// summary) diyagrama girmesi içindir.
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Xml.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using SiirtFistik.Web.Veri;

var cikti = args[0];
var asm = typeof(SiirtFistik.Cekirdek.Ortak.Para).Assembly;

// XML belge açıklamaları (varsa)
var ozet = new Dictionary<string, string>();
var xmlYol = Path.ChangeExtension(asm.Location, ".xml");
if (File.Exists(xmlYol))
    foreach (var m in XDocument.Load(xmlYol).Descendants("member"))
    {
        var s = m.Element("summary");
        if (s is null) continue;
        var metin = string.Join(" ", s.Nodes().Select(n => n is XElement e
            ? (e.Attribute("cref")?.Value.Split('.').Last() ?? e.Attribute("langword")?.Value ?? e.Value)
            : n.ToString())).Replace("\r", " ").Replace("\n", " ");
        while (metin.Contains("  ")) metin = metin.Replace("  ", " ");
        ozet[m.Attribute("name")!.Value] = metin.Trim();
    }

string Ozet(string anahtar) => ozet.GetValueOrDefault(anahtar) ?? "";
bool Bizim(Type t) => t.Assembly == asm || t.Namespace == "SiirtFistik.Web.Veri" && t.IsClass && !t.Name.Contains("<");
string TipAdi(Type t)
{
    var u = Nullable.GetUnderlyingType(t);
    if (u is not null) return TipAdi(u) + "?";
    if (t.IsArray) return TipAdi(t.GetElementType()!) + "[]";
    if (t.IsGenericType)
    {
        var ad = t.Name[..t.Name.IndexOf('`')];
        if (t.FullName?.StartsWith("System.ValueTuple") == true || t.Name.StartsWith("ValueTuple"))
            return "(" + string.Join(", ", t.GetGenericArguments().Select(TipAdi)) + ")";
        return ad + "<" + string.Join(", ", t.GetGenericArguments().Select(TipAdi)) + ">";
    }
    return t.Name switch { "String" => "string", "Int32" => "int", "Decimal" => "decimal", "Boolean" => "bool", "Void" => "void", "Object" => "object", "Int64" => "long", "Double" => "double", _ => t.Name };
}
IEnumerable<Type> IcTipler(Type t)
{
    if (Bizim(t) && !t.IsGenericParameter) { yield return t; yield break; }
    var u = Nullable.GetUnderlyingType(t); if (u is not null) { foreach (var x in IcTipler(u)) yield return x; yield break; }
    if (t.IsArray) { foreach (var x in IcTipler(t.GetElementType()!)) yield return x; yield break; }
    if (t.IsGenericType) foreach (var a in t.GetGenericArguments()) foreach (var x in IcTipler(a)) yield return x;
}
bool CokluMu(Type t) => t != typeof(string) && (t.IsArray || (t.IsGenericType && t.GetInterfaces().Concat([t]).Any(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IEnumerable<>)) && !t.Name.StartsWith("ValueTuple") && !(t.GetGenericTypeDefinition() == typeof(Func<,>))));
string Gorunurluk(MethodBase? m) => m is null ? "" : m.IsPublic ? "+" : m.IsAssembly ? "~" : m.IsFamily ? "#" : "-";
string[] RecordUretimi = ["<Clone>$", "Deconstruct", "PrintMembers", "Equals", "GetHashCode", "ToString", "op_Equality", "op_Inequality", "get_EqualityContract", "GetType"];

using var db0 = new VeriTabani(new DbContextOptionsBuilder<VeriTabani>().UseSqlite("Data Source=:memory:").Options);
var webVarliklar = db0.Model.GetEntityTypes().Select(e => e.ClrType).Where(c => c.Assembly != asm).ToList();
var tipler = asm.GetTypes()
    .Where(t => !t.IsDefined(typeof(CompilerGeneratedAttribute)) && !t.Name.StartsWith("<") && !t.IsNested || (t.IsNested && !t.Name.Contains('<') && !t.IsDefined(typeof(CompilerGeneratedAttribute))))
    .Where(t => t.Namespace?.StartsWith("SiirtFistik.Cekirdek") == true)
    .Concat(webVarliklar)
    .OrderBy(t => t.Namespace).ThenBy(t => t.Name).ToList();

var siniflar = new List<object>();
var iliskiler = new List<object>();
const BindingFlags BF = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
foreach (var t in tipler)
{
    var recordMu = t.GetMethod("<Clone>$") is not null || (t.IsValueType && t.GetMethod("PrintMembers", BF) is not null);
    var tur = t.IsEnum ? "enum" : t.IsInterface ? "interface" : (t.IsAbstract && t.IsSealed) ? "static" : recordMu ? (t.IsValueType ? "record struct" : "record") : t.IsValueType ? "struct" : t.IsAbstract ? "abstract" : "class";
    var modul = t.Namespace!.Replace("SiirtFistik.Cekirdek", "").Replace("SiirtFistik.", "").TrimStart('.');
    var ad = t.IsGenericType ? t.Name[..t.Name.IndexOf('`')] + "<" + string.Join(",", t.GetGenericArguments().Select(a => a.Name)) + ">" : t.Name;
    if (t.IsNested) ad = t.DeclaringType!.Name + "." + ad;
    var kimlik = t.FullName!.Replace("SiirtFistik.Cekirdek.", "").Replace("SiirtFistik.", "").Replace('+', '.');
    if (t.IsEnum)
    {
        siniflar.Add(new { kimlik, ad, modul, tur, ozet = Ozet("T:" + t.FullName!.Replace('+', '.')), gorunurluk = t.IsPublic || t.IsNestedPublic ? "+" : "~",
            degerler = Enum.GetNames(t).Select(n => new { ad = n, deger = Convert.ToInt32(Enum.Parse(t, n)), ozet = Ozet($"F:{t.FullName!.Replace('+', '.')}.{n}") }) });
        continue;
    }
    var ozellikler = new List<object>();
    foreach (var p in t.GetProperties(BF).Where(p => p.GetIndexParameters().Length == 0 && p.Name != "EqualityContract"))
    {
        var get = p.GetMethod; var set = p.SetMethod;
        var gor = Gorunurluk(get ?? set);
        var hesap = get is not null && set is null && p.GetCustomAttribute<CompilerGeneratedAttribute>() is null
            && !(t.GetField($"<{p.Name}>k__BackingField", BF) is not null);
        var statik = (get ?? set)!.IsStatic;
        ozellikler.Add(new { ad = p.Name, tip = TipAdi(p.PropertyType), gorunurluk = gor, statik,
            yazilir = set is null ? "" : set.IsPublic ? "public" : set.IsAssembly ? "internal" : set.IsPrivate ? "private" : "protected",
            hesaplanan = hesap && set is null, ozet = Ozet($"P:{t.FullName!.Replace('+', '.')}.{p.Name}") });
        if (!statik && get is not null && (get.IsPublic || get.IsAssembly))
            foreach (var hedef in IcTipler(p.PropertyType).Distinct())
                if (hedef != t)
                    iliskiler.Add(new { kaynak = kimlik, hedef = hedef.FullName!.Replace("SiirtFistik.Cekirdek.", "").Replace("SiirtFistik.", "").Replace('+', '.'), tur = "iliski", ad = p.Name, cokluk = CokluMu(p.PropertyType) ? "*" : (Nullable.GetUnderlyingType(p.PropertyType) is not null || new NullabilityInfoContext().Create(p).ReadState == NullabilityState.Nullable ? "0..1" : "1") });
    }
    var alanlar = t.GetFields(BF).Where(f => !f.Name.Contains('<') && (f.IsPublic || f.IsAssembly || f.IsLiteral || f.IsStatic) && !f.IsPrivate || (f.IsLiteral && f.IsPublic))
        .Select(f => new { ad = f.Name, tip = TipAdi(f.FieldType), gorunurluk = f.IsPublic ? "+" : f.IsAssembly ? "~" : "-", statik = f.IsStatic, sabit = f.IsLiteral, deger = f.IsLiteral ? f.GetRawConstantValue()?.ToString() : null, ozet = Ozet($"F:{t.FullName!.Replace('+', '.')}.{f.Name}") }).ToList();
    var yontemler = new List<object>();
    foreach (var m in t.GetMethods(BF).Where(m => !m.IsSpecialName && !m.Name.Contains('<') && (m.IsPublic || m.IsAssembly) && !(recordMu && RecordUretimi.Contains(m.Name)) && !m.IsDefined(typeof(CompilerGeneratedAttribute))))
    {
        var prm = m.GetParameters();
        var xmlAnahtar = $"M:{t.FullName!.Replace('+', '.')}.{m.Name}" + (prm.Length == 0 ? "" : "(" + string.Join(",", prm.Select(x => XmlTip(x.ParameterType))) + ")");
        yontemler.Add(new { ad = m.Name, donus = TipAdi(m.ReturnType), gorunurluk = Gorunurluk(m), statik = m.IsStatic,
            parametreler = prm.Select(x => new { ad = x.Name, tip = TipAdi(x.ParameterType), varsayilan = x.HasDefaultValue }), ozet = Ozet(xmlAnahtar) });
        foreach (var hedef in prm.SelectMany(x => IcTipler(x.ParameterType)).Concat(IcTipler(m.ReturnType)).Distinct())
            if (hedef != t)
                iliskiler.Add(new { kaynak = kimlik, hedef = hedef.FullName!.Replace("SiirtFistik.Cekirdek.", "").Replace("SiirtFistik.", "").Replace('+', '.'), tur = "kullanir", ad = m.Name, cokluk = "" });
    }
    var yapicilar = t.GetConstructors(BF).Where(c => c.IsPublic || c.IsAssembly).Select(c => new { gorunurluk = Gorunurluk(c), parametreler = c.GetParameters().Select(x => new { ad = x.Name, tip = TipAdi(x.ParameterType) }) }).ToList();
    if (t.BaseType is { } b && Bizim(b)) iliskiler.Add(new { kaynak = kimlik, hedef = b.FullName!.Replace("SiirtFistik.Cekirdek.", "").Replace("SiirtFistik.", ""), tur = "kalitim", ad = "", cokluk = "" });
    foreach (var i in t.GetInterfaces().Where(Bizim)) iliskiler.Add(new { kaynak = kimlik, hedef = i.FullName!.Replace("SiirtFistik.Cekirdek.", "").Replace("SiirtFistik.", ""), tur = "gercekler", ad = "", cokluk = "" });
    if (t.IsNested && Bizim(t.DeclaringType!)) iliskiler.Add(new { kaynak = kimlik, hedef = t.DeclaringType!.FullName!.Replace("SiirtFistik.Cekirdek.", "").Replace("SiirtFistik.", ""), tur = "ic", ad = "", cokluk = "" });
    siniflar.Add(new { kimlik, ad, modul, tur, gorunurluk = t.IsPublic || t.IsNestedPublic ? "+" : "~", ozet = Ozet("T:" + t.FullName!.Replace('+', '.')), ozellikler, alanlar, yontemler, yapicilar });
}

string XmlTip(Type t)
{
    if (t.IsByRef) return XmlTip(t.GetElementType()!) + "@";
    if (t.IsArray) return XmlTip(t.GetElementType()!) + "[]";
    if (t.IsGenericParameter) return "`" + t.GenericParameterPosition;
    if (t.IsGenericType)
    {
        var d = t.GetGenericTypeDefinition().FullName!; d = d[..d.IndexOf('`')];
        return d + "{" + string.Join(",", t.GetGenericArguments().Select(XmlTip)) + "}";
    }
    return t.FullName!.Replace('+', '.');
}

// Veritabanı modeli (EF Core)
using var db = new VeriTabani(new DbContextOptionsBuilder<VeriTabani>().UseSqlite("Data Source=:memory:").Options);
var tablolar = new List<object>();
foreach (var e in db.Model.GetEntityTypes().OrderBy(e => e.GetTableName()))
{
    var tablo = e.GetTableName()!;
    var so = StoreObjectIdentifier.Table(tablo, null);
    var pk = e.FindPrimaryKey()!;
    var fkSutun = e.GetForeignKeys().SelectMany(f => f.Properties).Select(p => p.Name).ToHashSet();
    var sutunlar = e.GetProperties().Select(p => new
    {
        ad = p.GetColumnName(so) ?? p.Name,
        ozellik = p.Name,
        tip = p.GetColumnType(so),
        clrTip = TipAdi(p.ClrType),
        bos = p.IsColumnNullable(so),
        pk = pk.Properties.Contains(p),
        fk = fkSutun.Contains(p.Name),
        uzunluk = p.GetMaxLength(),
        kimlikArtar = p.ValueGenerated == ValueGenerated.OnAdd && pk.Properties.Contains(p),
    }).OrderByDescending(s => s.pk).ToList();
    var fkler = e.GetForeignKeys().Select(f => new
    {
        sutunlar = f.Properties.Select(p => p.GetColumnName(so) ?? p.Name),
        hedefTablo = f.PrincipalEntityType.GetTableName(),
        hedefSutunlar = f.PrincipalKey.Properties.Select(p => p.GetColumnName(StoreObjectIdentifier.Table(f.PrincipalEntityType.GetTableName()!, null)) ?? p.Name),
        silinince = f.DeleteBehavior.ToString(),
        zorunlu = f.IsRequired,
        tekil = f.IsUnique,
        ad = f.GetConstraintName(so, StoreObjectIdentifier.Table(f.PrincipalEntityType.GetTableName()!, null)),
    }).ToList();
    var indeksler = e.GetIndexes().Select(i => new { sutunlar = i.Properties.Select(p => p.GetColumnName(so) ?? p.Name), tekil = i.IsUnique, filtre = i.GetFilter() }).ToList();
    tablolar.Add(new { ad = tablo, sinif = e.ClrType.FullName!.Replace("SiirtFistik.Cekirdek.", "").Replace("SiirtFistik.", ""), sutunlar, fkler, indeksler,
        sahipli = e.IsOwned() });
}
var ddl = db.Database.GenerateCreateScript();

var json = JsonSerializer.Serialize(new { olusturma = DateTime.Now.ToString("yyyy-MM-dd HH:mm"), siniflar, iliskiler, tablolar, ddl },
    new JsonSerializerOptions { WriteIndented = false, Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping });
File.WriteAllText(cikti, "window.MODEL = " + json + ";\n");
Console.WriteLine($"{siniflar.Count} tip, {iliskiler.Count} ilişki, {tablolar.Count} tablo");
