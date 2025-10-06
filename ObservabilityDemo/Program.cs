using OpenTelemetry;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using System.Diagnostics;

// OpenTelemetry konfigürasyonu
using var tracerProvider = Sdk.CreateTracerProviderBuilder()
    .SetResourceBuilder(ResourceBuilder.CreateDefault()
        .AddService("ObservabilityDemo", serviceVersion: "1.0.0"))
    .AddSource("ObservabilityDemo.*")
    .AddConsoleExporter()
    .SetSampler(new TraceIdRatioBasedSampler(1.0)) // %100 sampling (demo için)
    .Build();

// ActivitySource oluştur
using var activitySource = new ActivitySource("ObservabilityDemo.Main");

Console.WriteLine("🚀 OpenTelemetry Demo Uygulaması Başlatılıyor...");
Console.WriteLine("📊 Sampling Rate: %100 (Demo için)");
Console.WriteLine("📝 Trace'ler console'a yazdırılacak ");
Console.WriteLine();

// Ana işlem
await RunDemoAsync();

async Task RunDemoAsync()
{
    using var activity = activitySource.StartActivity("MainOperation");
    activity?.SetTag("operation.type", "demo");
    activity?.SetTag("user.id", "demo-user");

    Console.WriteLine("🔄 Ana işlem başlatılıyor...");
    
    // Simüle edilmiş işlemler
    await ProcessUserDataAsync();
    await CallExternalServiceAsync();
    await SaveToDatabaseAsync();
    
    Console.WriteLine("✅ Ana işlem tamamlandı!");
}

async Task ProcessUserDataAsync()
{
    using var activity = activitySource.StartActivity("ProcessUserData");
    activity?.SetTag("data.type", "user");
    activity?.SetTag("data.size", "1KB");

    Console.WriteLine("👤 Kullanıcı verisi işleniyor...");
    
    // Simüle edilmiş işlem süresi
    await Task.Delay(Random.Shared.Next(100, 500));
    
    // Hata simülasyonu (%10 şans)
    if (Random.Shared.NextDouble() < 0.1)
    {
        activity?.SetStatus(ActivityStatusCode.Error, "Veri işleme hatası");
        activity?.SetTag("error.type", "data-processing");
        Console.WriteLine("❌ Kullanıcı verisi işlenirken hata oluştu!");
        return;
    }
    
    Console.WriteLine("✅ Kullanıcı verisi başarıyla işlendi");
}

async Task CallExternalServiceAsync()
{
    using var activity = activitySource.StartActivity("CallExternalService");
    activity?.SetTag("service.name", "payment-service");
    activity?.SetTag("service.endpoint", "/api/payments");

    Console.WriteLine("🌐 Dış servis çağrısı yapılıyor...");
    
    // Simüle edilmiş HTTP çağrısı
    await Task.Delay(Random.Shared.Next(200, 800));
    
    // Timeout simülasyonu (%5 şans)
    if (Random.Shared.NextDouble() < 0.05)
    {
        activity?.SetStatus(ActivityStatusCode.Error, "Service timeout");
        activity?.SetTag("error.type", "timeout");
        Console.WriteLine("⏰ Servis çağrısı timeout oldu!");
        return;
    }
    
    Console.WriteLine("✅ Dış servis çağrısı başarılı");
}

async Task SaveToDatabaseAsync()
{
    using var activity = activitySource.StartActivity("SaveToDatabase");
    activity?.SetTag("db.name", "main-database");
    activity?.SetTag("db.operation", "insert");

    Console.WriteLine("💾 Veritabanına kayıt yapılıyor...");
    
    // Simüle edilmiş DB işlemi
    await Task.Delay(Random.Shared.Next(50, 300));
    
    // DB hatası simülasyonu (%3 şans)
    if (Random.Shared.NextDouble() < 0.03)
    {
        activity?.SetStatus(ActivityStatusCode.Error, "Database connection failed");
        activity?.SetTag("error.type", "database");
        Console.WriteLine("🗄️ Veritabanı bağlantı hatası!");
        return;
    }
    
    Console.WriteLine("✅ Veritabanına kayıt başarılı");
}

Console.WriteLine();
Console.WriteLine("🎯 Demo tamamlandı! Trace'leri yukarıda görebilirsiniz.");
Console.WriteLine("💡 Bu demo'da tüm trace'ler gösterildi (%100 sampling).");
Console.WriteLine("🔄 Uygulamayı tekrar çalıştırarak farklı trace'ler görebilirsiniz.");
