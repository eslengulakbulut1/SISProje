using Microsoft.AspNetCore.Mvc;
using SISWebServisleri.Models;
using SISWebServisleri.Services;
using IS = SISIsKatmani;
using VAR = SISVarliklar;

namespace SISWebServisleri.Controllers
{
    /// <summary>
    /// Summary description for CalisanServisi.
    /// </summary>
    /// 
    [ApiController]
    [Route("api/[controller]")]
    public class CalisanServisi : ControllerBase
    {
        
        [HttpPost("girisDogrula")]
        public IActionResult KullaniciGirisiDogrula([FromBody] GirisModel model)
        {
            try
            {
                int sonuc = IS.Calisan.KullaniciGirisiniDoğrula(model.EPosta, model.Parola);

                if (sonuc > 0)
                    return Ok(sonuc); // Başarılı giriş
                else
                    return Unauthorized("Giriş bilgileri geçersiz.");
            }
            catch (Exception ex)
            {
                Yardimci.HataKaydet(ex);
                return StatusCode(500, "Sunucu hatası oluştu.");
            }
        }

        [HttpGet("calisanGetir")]
        public ActionResult<VAR.Calisan> CalisanGetir(int calisanNo)
        {
            try
            {
                var calisan = IS.Calisan.CalisanGetir(calisanNo);
                if (calisan == null)
                    return NotFound($"Hasta bulunamadı (No: {calisanNo})");

                return Ok(calisan); // Tek bir çalışan döner
            }
            catch (Exception ex)
            {
                Yardimci.HataKaydet(ex);
                return StatusCode(500, "Sunucu hatası oluştu.");
            }
        }

        [HttpPut("{calisanNo}/parola")]
        public IActionResult ParolaDegistir(int calisanNo, [FromBody] ParolaDegistirModel model)
        {
            try
            {
                bool sonuc = IS.Calisan.ParolaDegistir(calisanNo, model.YeniParola);

                if (sonuc)
                    return Ok(true); // 200 OK + başarılı
                else
                    return BadRequest("Parola değiştirilemedi.");
            }
            catch (Exception ex)
            {
                Yardimci.HataKaydet(ex);
                return StatusCode(500, "Sunucu hatası oluştu.");
            }
        }

        [HttpPost("parola-sifirla")]
        public IActionResult ParolaSifirla([FromBody] ParolaSifirlaModel model)
        {
            try
            {
                bool sonuc = IS.Calisan.ParolaSifirla(model.EPosta, model.YeniParola);

                if (sonuc)
                    return Ok(new { mesaj = "Parola başarıyla sıfırlandı." });
                else
                    return BadRequest(new { hata = "Parola sıfırlanamadı." });
            }
            catch (Exception ex)
            {
                Yardimci.HataKaydet(ex);
                return StatusCode(500, new { hata = "Sunucu hatası oluştu." });
            }
        }

        [HttpPost("Kaydet")]
        public IActionResult CalisanKaydet([FromBody] VAR.Calisan calisan)
        {
            try
            {
                int sonuc = IS.Calisan.Kaydet(calisan);
                return Ok(sonuc); // 200 + ID gibi dönüş
            }
            catch (Exception ex)
            {
                Yardimci.HataKaydet(ex);
                return StatusCode(500, "Sunucu hatası oluştu.");
            }
        }

        [HttpGet("Calisan-Listele")]
        public ActionResult<IEnumerable<VAR.Calisan>> CalisanlariListele([FromQuery] string ad = "", [FromQuery] string soyad = "")
        {
            try
            {
                var calisanlar = IS.Calisan.CalisanlariListele(ad, soyad);
                return Ok(calisanlar ?? Array.Empty<VAR.Calisan>());
            }
            catch (Exception ex)
            {
                Yardimci.HataKaydet(ex);
                return StatusCode(500, "Sunucu hatası oluştu.");
            }
        }

        [HttpGet("Uzmanlari-Listele")]
        public ActionResult<IEnumerable<VAR.Calisan>> UzmanlariListele()
        {
            try
            {
                var calisanlar = IS.Calisan.UzmanlariListele();
                return Ok(calisanlar ?? Array.Empty<VAR.Calisan>());
            }
            catch (Exception ex)
            {
                Yardimci.HataKaydet(ex);
                return StatusCode(500, "Sunucu hatası oluştu.");
            }
        }

    }

}


