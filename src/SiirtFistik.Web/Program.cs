using System.Globalization;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using SiirtFistik.Cekirdek.Kalite;
using SiirtFistik.Cekirdek.Odemeler;
using SiirtFistik.Cekirdek.Satis;
using SiirtFistik.Web.Veri;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages(o =>
{
    // Ana site (/) herkese açık; panel (/panel) yalnızca kooperatif personeline (KK-015, KK-016),
    // Hesabım (/hesabim) yalnızca üreticiye (KK-037, KB-UG-06).
    o.Conventions.AuthorizeFolder("/Panel", Oturum.PersonelPolitikasi);
    // Personel yönetimi yalnızca yöneticiye açık (KK-033).
    o.Conventions.AuthorizeFolder("/Panel/Personel", Oturum.YoneticiPolitikasi);
    o.Conventions.AllowAnonymousToPage("/Panel/Giris");
    o.Conventions.AllowAnonymousToPage("/Panel/Kurulum");
    o.Conventions.AllowAnonymousToPage("/Panel/YetkiYok");
    o.Conventions.AuthorizeFolder("/Hesabim", Oturum.UreticiPolitikasi);
    o.Conventions.AllowAnonymousToPage("/Hesabim/IlkGiris");
    // Müşteri sayfaları (/siparislerim) yalnızca müşteriye; kayıt sayfası (/kayit) herkese açık (KK-040).
    o.Conventions.AuthorizeFolder("/Siparislerim", Oturum.MusteriPolitikasi);
    // Sitedeki "Giriş" bağlantısının kısa adresi: /giris (üretici sekmesi açılır).
    o.Conventions.AddPageRoute("/Panel/Giris", "giris");
});

// Form okuyucusunun (model bağlama) hata mesajları Türkçe. Ör. tanımsız bir ürün türü değeri gelirse.
builder.Services.Configure<Microsoft.AspNetCore.Mvc.MvcOptions>(o =>
{
    var m = o.ModelBindingMessageProvider;
    m.SetAttemptedValueIsInvalidAccessor((deger, alan) => $"\"{deger}\" değeri {alan} için geçerli değil.");
    m.SetNonPropertyAttemptedValueIsInvalidAccessor(deger => $"\"{deger}\" değeri geçerli değil.");
    m.SetValueIsInvalidAccessor(deger => $"\"{deger}\" değeri geçerli değil.");
    m.SetValueMustBeANumberAccessor(alan => $"{alan} bir sayı olmalıdır.");
    m.SetNonPropertyValueMustBeANumberAccessor(() => "Bu alan bir sayı olmalıdır.");
    m.SetValueMustNotBeNullAccessor(_ => "Bu alan boş bırakılamaz.");
});

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(o =>
    {
        o.LoginPath = "/giris"; // Panelden gelen personel sekmesini, Hesabım'dan gelen üretici sekmesini görür.
        o.AccessDeniedPath = "/Panel/YetkiYok";
        o.ExpireTimeSpan = TimeSpan.FromHours(10);
        o.SlidingExpiration = true;
        o.Events.OnValidatePrincipal = Oturum.DogrulaAsync;
    });
builder.Services.AddAuthorization(o =>
{
    o.AddPolicy(Oturum.YoneticiPolitikasi, p => p.RequireRole(nameof(SiirtFistik.Cekirdek.Personeller.PersonelRolu.Yonetici)));
    o.AddPolicy(Oturum.PersonelPolitikasi, p => p.RequireRole(
        nameof(SiirtFistik.Cekirdek.Personeller.PersonelRolu.Personel), nameof(SiirtFistik.Cekirdek.Personeller.PersonelRolu.Yonetici)));
    o.AddPolicy(Oturum.UreticiPolitikasi, p => p.RequireRole(Oturum.UreticiRolu));
    o.AddPolicy(Oturum.MusteriPolitikasi, p => p.RequireRole(Oturum.MusteriRolu));
});

builder.Services.AddDbContext<VeriTabani>(o =>
    o.UseSqlite(builder.Configuration.GetConnectionString("VeriTabani")));
builder.Services.AddSingleton(TimeProvider.System);

// Ana sitedeki örnek alış fiyatları tek yerden (appsettings: OrnekFiyatlar) gelir (KK-030).
builder.Services.Configure<OrnekFiyatAyarlari>(builder.Configuration.GetSection(OrnekFiyatAyarlari.Bolum));
builder.Services.Configure<OrnekSatisFiyatAyarlari>(builder.Configuration.GetSection(OrnekSatisFiyatAyarlari.Bolum));

// Kalite sınırları ve kesinti oranları ayardan gelir, herkese aynı uygulanır (KK-036, B-009, B-010).
// Hatalı ayarla uygulama başlamaz.
var kaliteAyarlari = builder.Configuration.GetSection(KaliteAyarlari.Bolum).Get<KaliteAyarlari>() ?? new();
kaliteAyarlari.Denetle();
builder.Services.AddSingleton(kaliteAyarlari);
var kesintiAyarlari = builder.Configuration.GetSection(KesintiAyarlari.Bolum).Get<KesintiAyarlari>() ?? new();
kesintiAyarlari.Denetle();
builder.Services.AddSingleton(kesintiAyarlari);
// Satış ayarları (KK-040): toptan eşiği, miktar adımı, kargo ücreti, havale bilgisi. Değerler örnektir.
var satisAyarlari = builder.Configuration.GetSection(SatisAyarlari.Bolum).Get<SatisAyarlari>() ?? new();
satisAyarlari.Denetle();
builder.Services.AddSingleton(satisAyarlari);

// Türkçe karakterleri HTML'de &#x130; gibi kodlamadan yaz.
builder.Services.Configure<Microsoft.Extensions.WebEncoders.WebEncoderOptions>(o =>
    o.TextEncoderSettings = new System.Text.Encodings.Web.TextEncoderSettings(System.Text.Unicode.UnicodeRanges.All));
builder.Services.AddSingleton<IPasswordHasher<Personel>, PasswordHasher<Personel>>();
// Üretici parolası ve giriş kodu da aynı yöntemle özetlenir (KB-UG-03).
builder.Services.AddSingleton<IPasswordHasher<SiirtFistik.Cekirdek.Ureticiler.Uretici>, PasswordHasher<SiirtFistik.Cekirdek.Ureticiler.Uretici>>();
builder.Services.AddSingleton<IPasswordHasher<SiirtFistik.Cekirdek.Satis.Musteri>, PasswordHasher<SiirtFistik.Cekirdek.Satis.Musteri>>();

var app = builder.Build();

// Taslak aşamasında şema sık değişecek: göç (migration) yerine EnsureCreated.
// Şema değişince siirtfistik.db dosyasını silmek yeterli.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<VeriTabani>();
    db.Database.EnsureCreated();
    // Gösterim için örnek veri. Yalnızca ayarda açıksa ve hiç üretici yokken yüklenir.
    if (app.Configuration.GetValue<bool>("OrnekVeriYukle"))
        OrnekVeri.Yukle(db, kaliteAyarlari, kesintiAyarlari,
            scope.ServiceProvider.GetRequiredService<Microsoft.Extensions.Options.IOptions<OrnekFiyatAyarlari>>().Value,
            scope.ServiceProvider.GetRequiredService<Microsoft.Extensions.Options.IOptions<OrnekSatisFiyatAyarlari>>().Value, app.Services.GetRequiredService<TimeProvider>().GetLocalNow().DateTime);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

var tr = new CultureInfo("tr-TR");
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(tr),
    SupportedCultures = [tr],
    SupportedUICultures = [tr],
});

// Ders sunumu (proje kökündeki sunum/ klasörü) /sunum adresinden sunulur. Sunumun sağındaki pencere bu siteyi
// gösterir; form içeren sayfalar yalnızca aynı kökenden çerçevelenebildiği için (X-Frame-Options: SAMEORIGIN)
// sunum ayrı bir dosya olarak değil, sitenin kendisinden açılır (KK-044). Klasör yoksa (yayında) hiçbir şey eklenmez.
var sunumKlasoru = Path.GetFullPath(Path.Combine(app.Environment.ContentRootPath, "..", "..", "sunum"));
if (Directory.Exists(sunumKlasoru))
{
    var sunumDosyalari = new Microsoft.Extensions.FileProviders.PhysicalFileProvider(sunumKlasoru);
    app.UseDefaultFiles(new DefaultFilesOptions { FileProvider = sunumDosyalari, RequestPath = "/sunum" });
    app.UseStaticFiles(new StaticFileOptions { FileProvider = sunumDosyalari, RequestPath = "/sunum" });
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages().WithStaticAssets();

app.Run();
