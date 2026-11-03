#  ClinicFlow
### Özel Hastaneler İçin Web Tabanlı Randevu ve Hasta Yönetim Sistemi

ClinicFlow, özel hastanelerin hasta kayıtlarını, doktor bilgilerini, polikliniklerini ve randevu süreçlerini dijital ortamda yönetmesini sağlayan web tabanlı bir hastane yönetim sistemidir.

Sistem; hasta kayıtları, doktor yönetimi, poliklinik işlemleri, randevu oluşturma, doktor çalışma takvimi ve hasta geçmişi gibi temel süreçleri tek bir platform üzerinden yönetmeyi amaçlar.

Rol bazlı yetkilendirme sayesinde hastalar, doktorlar ve hastane personeli kendilerine tanımlanan işlemleri gerçekleştirebilir.

---

##  ClinicFlow İş Akışı

### 1. Hastane ve Poliklinik Yönetimi

Sisteme tanımlanan hastanenin poliklinikleri oluşturulur. Her poliklinik kendi uzmanlık alanı ve doktorlarıyla ilişkilendirilir.

Hastane yöneticisi poliklinik ekleme, düzenleme ve aktiflik durumlarını yönetebilir.

### 2. Doktor Kayıtları

Hastane yöneticisi sisteme doktor eklerken doktorun kişisel ve mesleki bilgilerini kaydeder.

Her doktor ilgili poliklinikle ilişkilendirilir.

Doktorların uzmanlık alanları, çalışma günleri, çalışma saatleri ve randevu kabul durumları sistem üzerinden takip edilir.

### 3. Hasta Kaydı

Hastalar kendi hesaplarını oluşturarak sisteme kayıt olabilir veya hastane personeli tarafından sisteme eklenebilir.

Her hasta için benzersiz bir hasta kaydı oluşturulur.

Kayıtlı hastalar kişisel bilgilerini görüntüleyebilir ve randevu işlemlerini gerçekleştirebilir.

### 4. Randevu Oluşturma

Hasta randevu almak istediği polikliniği, doktoru, tarihi ve uygun saat dilimini seçer.

Sistem doktorun çalışma takvimini kontrol ederek uygun randevu saatlerini listeler.

Hasta tercih ettiği zaman dilimini seçerek randevusunu oluşturur.

Oluşturulan randevu; hasta, doktor ve ilgili poliklinik bilgileriyle ilişkilendirilir.

Aynı doktorun aynı zaman diliminde birden fazla randevu almasının önüne geçilir.

### 5. Randevu Takibi

Hastalar kendi hesapları üzerinden yaklaşan ve geçmiş randevularını görüntüleyebilir.

Gerekli koşullar sağlandığında mevcut randevularını iptal edebilir.

Doktorlar kendilerine ait randevuları tarih ve saat bilgilerine göre listeleyebilir.

Randevular bekliyor, onaylandı, tamamlandı ve iptal edildi gibi durumlarla takip edilir.

### 6. Hasta Geçmişi

Hastaların geçmiş randevuları ve muayene kayıtları sistemde saklanır.

Doktorlar yetkileri dahilinde ilgili hastaların geçmiş kayıtlarını inceleyebilir.

İlerleyen geliştirme aşamalarında muayene notları, tanı bilgileri ve tedavi süreçlerinin de sisteme eklenmesi planlanmaktadır.

### 7. Yönetim Paneli ve Raporlama

Hastane yöneticisi sistemin genel durumunu tek bir panel üzerinden takip edebilir.

Panelde aşağıdaki bilgilerin görüntülenmesi hedeflenmektedir:

- Toplam hasta sayısı
- Kayıtlı doktor sayısı
- Poliklinik sayısı
- Günlük randevu sayısı
- Bekleyen randevular
- Tamamlanan ve iptal edilen randevular
- Doktor bazlı randevu yoğunluğu

---

##  Kullanıcı Rolleri ve Yetkileri

| Kullanıcı Rolü | Yetkiler |
|---|---|
| Sistem Yöneticisi | Sistem ayarları, hastane tanımlama ve genel kullanıcı yönetimi |
| Hastane Personeli | Hasta kayıtları, randevu oluşturma ve hasta kabul işlemleri |
| Doktor | Kendi randevularını görüntüleme, muayene ve hasta geçmişi işlemleri |
| Hasta | Profil yönetimi, randevu oluşturma, randevu görüntüleme ve iptal |

Kullanıcıların erişebileceği ekranlar ve gerçekleştirebileceği işlemler rol bazlı yetkilendirme ile sınırlandırılır.

---

## 🛠️ Teknik Altyapı

| Teknoloji | Kullanım Amacı |
|---|---|
| C# | Backend programlama dili |
| ASP.NET Core MVC | Web uygulaması geliştirme altyapısı |
| Microsoft SQL Server | İlişkisel veritabanı yönetimi |
| Entity Framework Core | ORM ve veritabanı işlemleri |
| ASP.NET Core Identity | Kullanıcı kimlik doğrulama ve yetkilendirme |
| HTML5 | Sayfa yapısı |
| CSS3 | Arayüz tasarımı |
| JavaScript | Dinamik kullanıcı etkileşimleri |
| Bootstrap 5 | Responsive arayüz bileşenleri |
| Visual Studio 2022 | Geliştirme ortamı |
| Git & GitHub | Versiyon kontrolü |

---

##  Veritabanı Yapısı

ClinicFlow veritabanı, hastane süreçlerini ve kullanıcılar arasındaki ilişkileri yönetebilecek şekilde ilişkisel veritabanı yaklaşımıyla tasarlanmaktadır.

Planlanan temel tablolar:

| Tablo | Görevi |
|---|---|
| Hospitals | Hastane bilgilerini saklar. |
| Users | Sisteme giriş yapan kullanıcıların bilgilerini tutar. |
| Roles | Kullanıcı rollerini tanımlar. |
| Patients | Hasta kişisel ve iletişim bilgilerini saklar. |
| Doctors | Doktor bilgilerini ve uzmanlık alanlarını tutar. |
| Departments | Hastane polikliniklerini ve bölümlerini saklar. |
| DoctorSchedules | Doktorların çalışma gün ve saatlerini tutar. |
| Appointments | Hasta ve doktor arasındaki randevu kayıtlarını saklar. |
| AppointmentStatuses | Randevu durumlarını tanımlar. |
| MedicalRecords | Muayene ve hasta geçmişi kayıtlarını saklar. |
| Notifications | Kullanıcılara ait bildirimleri tutar. |
| AuditLogs | Sistem üzerindeki önemli işlem geçmişini saklar. |

Tablolar arasındaki ilişkiler, veri bütünlüğü ve normalizasyon kuralları dikkate alınarak oluşturulacaktır.

---

##  Mimari Yapı

Projenin sürdürülebilir, modüler ve geliştirilebilir olması amacıyla katmanlı mimari yaklaşımı kullanılacaktır.

### Presentation Layer
- Kullanıcı arayüzü
- MVC Controller yapısı
- Razor View dosyaları
- Form ve kullanıcı etkileşimleri

### Business Layer
- İş kuralları
- Veri doğrulama işlemleri
- Randevu uygunluk kontrolleri
- Yetkilendirme ve süreç yönetimi

### Data Access Layer
- Entity Framework Core
- Veritabanı bağlantısı
- CRUD işlemleri
- Veri erişim ve sorgulama işlemleri

Katmanların birbirinden ayrılmasıyla kod tekrarının azaltılması, bakım kolaylığı ve uygulamanın genişletilebilirliği hedeflenmektedir.

---

##  Demo Kullanıcı Hesapları

Farklı kullanıcı rollerinin sistem üzerindeki yetkilerini ve erişebildiği ekranları inceleyebilmek amacıyla örnek kullanıcı hesapları sunulacaktır.

Uygulama ilk kez çalıştırıldığında aşağıdaki demo hesaplarının otomatik oluşturulması planlanmaktadır.

| Rol | Ad Soyad | E-posta | Şifre |
|---|---|---|---|
| Sistem Yöneticisi | Admin User | admin@clinicflow.test | Admin123! |
| Hastane Personeli | Ayşe Yılmaz | personel@clinicflow.test | Personel123! |
| Doktor | Dr. Mehmet Demir | doktor@clinicflow.test | Doktor123! |
| Hasta | Zeynep Kaya | hasta@clinicflow.test | Hasta123! |

### Kullanıcı Rolleriyle Sisteme Erişim

- **Sistem Yöneticisi:** Kullanıcıları, hastane bilgilerini ve sistem genelindeki yönetim işlemlerini gerçekleştirebilir.
- **Hastane Personeli:** Hasta kayıtlarını yönetebilir, yeni randevu oluşturabilir ve hasta kabul işlemlerini gerçekleştirebilir.
- **Doktor:** Kendisine ait randevuları görüntüleyebilir ve muayene işlemlerini yönetebilir.
- **Hasta:** Kendi profilini görüntüleyebilir, randevu oluşturabilir ve mevcut randevularını takip edebilir.

> Not: Demo hesapları geliştirme ve test ortamında kullanılmak üzere hazırlanmaktadır.

---


##  Geliştirme Durumu

**Proje geliştirme aşamasındadır.**

### Planlanan Özellikler

- [ ] Kullanıcı kayıt ve giriş sistemi
- [ ] Rol bazlı yetkilendirme
- [ ] Hastane yönetimi
- [ ] Hasta kayıt ve yönetim modülü
- [ ] Doktor kayıt ve yönetim modülü
- [ ] Poliklinik yönetimi
- [ ] Doktor çalışma takvimi
- [ ] Randevu oluşturma ve yönetme
- [ ] Randevu iptal ve durum takibi
- [ ] Randevu çakışma kontrolü
- [ ] Hasta geçmişi ve muayene kayıtları
- [ ] Yönetim paneli
- [ ] İstatistik ve raporlama
- [ ] Test ve hata yönetimi

---

##  Güvenlik ve Veri Gizliliği

ClinicFlow geliştirilirken hasta bilgilerinin gizliliği ve veri güvenliği ön planda tutulacaktır.

- Rol bazlı erişim kontrolü
- Güvenli kullanıcı kimlik doğrulama
- Yetkisiz veri erişiminin engellenmesi
- Veri doğrulama ve hata yönetimi
- Önemli işlemlerin kayıt altına alınması
- Kişisel sağlık verilerinin korunmasına yönelik güvenlik önlemleri

Sistem tasarımında KVKK gereklilikleri dikkate alınacaktır.

---

##  Projenin Amacı

ClinicFlow'un temel amacı, özel hastanelerde yürütülen hasta kayıt ve randevu süreçlerini daha düzenli, erişilebilir ve yönetilebilir hale getirmektir.

Modüler mimarisi sayesinde farklı hastane ihtiyaçlarına göre genişletilebilecek bir yazılım altyapısı oluşturulması hedeflenmektedir.

---
