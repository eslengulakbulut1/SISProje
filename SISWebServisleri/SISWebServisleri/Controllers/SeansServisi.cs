using Microsoft.AspNetCore.Mvc;
using SISWebServisleri.Models;
using SISWebServisleri.Services;
using IS = SISIsKatmani;
using VAR = SISVarliklar;

namespace SISWebServisleri.Controllers
{
    /// <summary>
    /// Summary description for SeansServisi.
    /// </summary>
    /// 
    [ApiController]
    [Route("api/[controller]")]
    public class SeansServisi : ControllerBase
    {
        [HttpPost("Seans-Kaydet")]
        public IActionResult SeansKaydet([FromBody] VAR.Seans seans)
        {
            try
            {
                int sonuc = IS.Seans.Kaydet(seans);
                return Ok(sonuc); // 200 + ID gibi dönüş
            }
            catch (Exception ex)
            {
                Yardimci.HataKaydet(ex);
                return StatusCode(500, "Sunucu hatası oluştu.");
            }
        }

        [HttpGet("Uzman-Seanslari-Listele")]
        public ActionResult<IEnumerable<VAR.Seans>> UzmanSeanslariListele(int uzmanNo)
        {
            try
            {
                var seanslar = IS.Seans.UzmanSeanslariniListele(uzmanNo);
                return Ok(seanslar ?? Array.Empty<VAR.Seans>());
            }
            catch (Exception ex)
            {
                Yardimci.HataKaydet(ex);
                return StatusCode(500, "Sunucu hatası oluştu.");
            }
        }

        [HttpPost("iptal-et")]
        public IActionResult IptalEt([FromBody] VAR.Seans seans)
        {
            try
            {
                bool sonuc = IS.Seans.IptalEt(seans);

                if (sonuc)
                    return Ok(new { mesaj = "Seans başarıyla iptal edildi." });
                else
                    return BadRequest(new { hata = "Seans iptal edilemedi." });
            }
            catch (Exception ex)
            {
                Yardimci.HataKaydet(ex);
                return StatusCode(500, new { hata = "Sunucu hatası oluştu." });
            }
        }

        [HttpGet("Son-Randevu-Bilgisi")]
        public ActionResult<VAR.Seans> SonRandevuBilgisiGetir(int hastaNo)
        {
            try
            {
                var seans = IS.Seans.SonRandevuBilgisiGetir(hastaNo);
                if (seans == null)
                    return NotFound($"Hasta için randevu bulunamadı (Hasta No: {hastaNo})");

                return Ok(seans);
            }
            catch (Exception ex)
            {
                Yardimci.HataKaydet(ex);
                return StatusCode(500, "Sunucu hatası oluştu.");
            }
        }

        [HttpGet("Son-Seans-Bilgisi")]
        public ActionResult<VAR.Seans> SonSeansBilgisiGetir(int hastaNo)
        {
            try
            {
                var seans = IS.Seans.SonSeansBilgisiGetir(hastaNo);
                if (seans == null)
                    return NotFound($"Hasta için seans bulunamadı (Hasta No: {hastaNo})");

                return Ok(seans);
            }
            catch (Exception ex)
            {
                Yardimci.HataKaydet(ex);
                return StatusCode(500, "Sunucu hatası oluştu.");
            }
        }

        [HttpPost("randevu-kaydet")]
        public IActionResult RandevuKaydet([FromBody] RandevuModel model)
        {
            try
            {
                bool sonuc = IS.Seans.RandevuKaydet(model.SeansNo, model.HastaNo);

                if (sonuc)
                    return Ok(new { mesaj = "Randevu başarıyla kaydedildi." });
                else
                    return BadRequest(new { hata = "Randevu kaydedilemedi." });
            }
            catch (Exception ex)
            {
                Yardimci.HataKaydet(ex);
                return StatusCode(500, new { hata = "Sunucu hatası oluştu." });
            }
        }

        [HttpPost("randevu-iptal-et")]
        public IActionResult RandevuIptalEt([FromBody] RandevuModel model)
        {
            try
            {
                bool sonuc = IS.Seans.RandevuIptalEt(model.SeansNo);

                if (sonuc)
                    return Ok(new { mesaj = "Randevu başarıyla iptal edildi." });
                else
                    return BadRequest(new { hata = "Randevu iptal edilemedi." });
            }
            catch (Exception ex)
            {
                Yardimci.HataKaydet(ex);
                return StatusCode(500, new { hata = "Sunucu hatası oluştu." });
            }
        }

        [HttpGet("Hasta-Seanslari-Listele")]
        public ActionResult<IEnumerable<VAR.Seans>> HastaSeanslariniListele(int hastaNo)
        {
            try
            {
                var seanslar = IS.Seans.HastaSeanslariniListele(hastaNo);
                return Ok(seanslar ?? Array.Empty<VAR.Seans>());
            }
            catch (Exception ex)
            {
                Yardimci.HataKaydet(ex);
                return StatusCode(500, "Sunucu hatası oluştu.");
            }
        }

        [HttpPut("not-guncelle")]
        public IActionResult NotGuncelle([FromBody] SeansNotuModel model)
        {
            try
            {
                bool sonuc = IS.Seans.NotGuncelle(model.SeansNo, model.SeansNotu);

                if (sonuc)
                    return Ok(new { mesaj = "Seans notu başarıyla güncellendi." });
                else
                    return BadRequest(new { hata = "Seans notu güncellenemedi." });
            }
            catch (Exception ex)
            {
                Yardimci.HataKaydet(ex);
                return StatusCode(500, new { hata = "Sunucu hatası oluştu." });
            }
        }
    }
}


