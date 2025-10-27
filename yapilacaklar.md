2) Oyuncu (Player)

Sahne Üzerindeki Bileşenler

Rigidbody2D: Body Type = Dynamic, Gravity Scale = 0, Collision Detection = Discrete (yeterli)

Collider2D: (Capsule/Box), isTrigger = false

Hareket scriptini kendin yazacaksın; kabul kriterleri:

“D” + “W” çapraz gidişte hız artmıyor (normalize).

Gamepad sol çubukla aynı his.

Delta-time bağımsız (Editörde Time Scale ile test et).

Test

Klavye ve gamepad ile kenarlarda takılma/oscillation olmamalı.

Max hıza kısa sürede ulaşıp “yüzen” his bırakmamalı.

3) Düşman (Enemy)

Prefab Bileşenleri

Rigidbody2D: Body Type = Kinematic (birbirini itmesinler)

Collider2D: isTrigger = false, Layer = Enemy

Health (kendi bileşenin): maxHP, Current, OnDeath olayı gibi basit durum.

Davranış

Hedef: Player transform

Yön: (playerPos - enemyPos) normalize

Taşıma: Rigidbody2D.MovePosition (Kinematic olduğu için sorunsuz)

Dönüş (opsiyon): Sprite yönünü hareket yönüne baktır.

Test

En az 3–5 düşman aynı anda oyuncuya akar; birbirini itemez/çarpışmaz (Kinematic + non-trigger collider ile overlap hissi minimum).

4) Mermi & Silah (Projectile & Weapon)

Mermi Prefab

Rigidbody2D: Body Type = Dynamic, Gravity = 0, Collision Detection = Continuous (hızlı mermi tünellemesin)

Collider2D: isTrigger = true, Layer = Projectile

Basit yaşam döngüsü: “Başlangıç pozisyonu + menzil aşıldı mı → yok ol” veya “yaşam süresi” (3–5 sn) sonra yok ol.

Çarpışma Mantığı

Trigger olayı: OnTriggerEnter2D

Filtre: sadece Enemy layer (LayerMask ile)

Etki: Health bileşenini bul → hasar uygula → mermiyi yok et.

Silah Davranışı (Player üstünde)

fireInterval (saniye), targetRadius, bulletSpeed, bulletRange, damage

Hedef seçimi: OverlapCircleAll ile yarıçap içindeki en yakın Enemy

Ateş: hedef bulunursa mermi prefab instantiate + hız/yön verilmesi

Ateş yönü: hedef − silah konumu

Test

Projectile → Player/Default çarpışmaları kapalı olduğu için oyuncuyu vurmaz.

Çok yakın/hedef yoksa ateş edilmez; hedef girince ateş başlar.

Menzil bitince mermi kaybolur (memory leak yok).

5) Durum Etkileri (Slow/Stun/Knockback)

Tasarım (kod yazmadan)

Slowable özelliği olan düşman:

baseSpeed, currentSpeed, slowMultiplier, slowTimer

Kural: Aynı anda bir slow varsa ya en yüksek yavaşlatmayı uygula ya da süre yenile (ikisini de test et).

Stunnable:

isStunned, stunTimer

Kural: Stun varken AI güncellenmez; timer biterse açılır.

Knockback (istersen):

Yön = çarpışma noktasından düşmana doğru (veya merminin velocity yönü)

Kuvvet = sabit çarpı mermi “impulse”

Düşmanda Rigidbody2D yoksa, knockback’i “konum ofseti” olarak uygula (çok gerekmedikçe önerilmez; fizik dışı his verir).

Test

%50 slow 2 sn → 2 sn sonra hız eski haline döner.

Stun 0.3 sn → bu sürede düşman yaklaşmaz/hareket etmez.

Knockback varsa, duvarlara saplanma/flip olmaz (Layer Matrix ve collider şekline dikkat).

6) Spawner (Akış ve Zorluk)

Parametreler

spawnRadius: oyuncu çevresine dairesel spawn (ekran dışından)

interval: başlangıçta 1.0 sn, zamanla azalır (örn. her 30 sn’de −0.1 sn, minimum 0.2 sn)

perWave: başlangıçta 1–2, zamanla artar

Düşman türleri (ileriye hazırlık): basit, hızlı, tank

Test

İlk 30 sn kolay; 60 sn’de orta; 90+ sn’de yoğunluk artar.

Spawn noktası oyuncunun tam üstüne/ekrana göze batacak yakınlıkta doğurmasın (radius yeterince büyük).

7) UI (Minimum)

HP bar (oyuncu), opsiyonel XP bar

Basit timer (hayatta kalma süresi)

FPS/Stats (Gizmos veya basit bir metin) — performans gözlemi

8) Hata Ayıklama Kontrol Listesi

Mermi düşmana değmiyor

Mermi collider isTrigger = true, Düşman collider isTrigger = false

En az birinde Rigidbody2D var mı? (Mermi tarafında var.)

Layer Matrix: Projectile ↔ Enemy açık mı?

Mermi çok hızlı → Continuous açık mı?

Mermi oyuncuya çarpıyor

Projectile ↔ Player Matrix kapalı mı?

Oyuncu collider’ı doğru layer’da mı?

Düşmanlar birbirine takılıyor

Düşman Rigidbody2D = Kinematic mi?

Collider şekli aşırı geniş mi? (Box yerine Capsule/daire deneyebilirsin)

Performans düşüyor

Instantiate/Destroy çok mu? → Bir sonraki sprintte Object Pooling

Overlap radius çok büyük mü? → hedef arama yarıçapını düşür.

9) Sprint Planı (2–3 saatlik dilimler)

Temel sahne + Player hareket (DoD: düzgün hareket + normalize)

Enemy prefab + takip (DoD: oyuncuya akıcı yaklaşma)

Mermi prefab + çarpışma (DoD: düşmanı vurunca yok et)

Otomatik hedefleme & ateş (DoD: en yakına düzenli atış)

Spawner + zorluk eğrisi (DoD: 90 sn akıcı akış)

Status efektleri (slow/stun) (DoD: süreli ve temiz geri dönüş)

Temel UI (HP/timer), küçük polish

10) Git / İş Akışı Önerisi

Her sprint için kısa bir issue: “Enemy Follow MVP”

AC (Acceptance Criteria) kutuları: 3–5 madde

Branch adı: feature/enemy-follow-mvp

Commit mesajları: “enemy: follow uses kinematic move; clamp distance; gizmos draw radius”

PR’da kısa video/gif ekle (30 sn)
