using Microsoft.AspNetCore.Mvc;
using IS = SISIsKatmani;
using VAR = SISVarliklar;
using System;
using SISWebServisleri.Services;
using SISWebServisleri.DTOs;

namespace SISWebServisleri.Controllers
{
    [ApiController]
    [Route("api/HastaServisi")] 
    public class HastaController : ControllerBase
    {
        /// <summary>
        /// Yeni hasta kaydı oluşturur.
        /// POST: /api/hastalar
        /// </summary>
        [HttpPost("Kaydet")]
        public IActionResult HastaKaydet([FromBody] VAR.Hasta hasta)
        {
            try
            {
                int sonuc = IS.Hasta.Kaydet(hasta);
                return Ok(sonuc); // 200 + ID gibi dönüş
            }
            catch (Exception ex)
            {
                Yardimci.HataKaydet(ex);
                return StatusCode(500, "Sunucu hatası oluştu.");
            }
        }

        /// <summary>
        /// Belirli bir hastayı getirir.
        /// GET: /api/hastalar/5
        /// </summary>
        [HttpGet("{hastaNo}")]
        
        public ActionResult<HastaDTO> HastaGetir(int hastaNo)
        {
            try
            {
                var hasta = IS.Hasta.HastaGetir(hastaNo);
                if (hasta == null)
                    return NotFound($"Hasta bulunamadı (No: {hastaNo})");

                var dto = new HastaDTO
                {
                    HastaNo = hasta.No,
                    Ad = hasta.Ad,
                    Soyad = hasta.Soyad,
                    Telefon = hasta.CepTel
                };

                return Ok(dto);
            }
            catch (Exception ex)
            {
                Yardimci.HataKaydet(ex);
                return StatusCode(500, "Sunucu hatası oluştu.");
            }
        }


        /// <summary>
        /// Ad ve soyad bilgisine göre hastaları listeler.
        /// GET: /api/hastalar?ad=Ali&soyad=Yılmaz
        /// </summary>

        [HttpGet("Hastalari-Listele")]
        public ActionResult<IEnumerable<HastaDTO>> HastalariListele([FromQuery] string ad = "", [FromQuery] string soyad = "")
        {
            try
            {
                var hastalar = IS.Hasta.HastalariListele(ad, soyad);

                var dtoList = hastalar?.Select(h => new HastaDTO
                {
                    HastaNo = h.No,
                    Ad = h.Ad,
                    Soyad = h.Soyad,
                    Telefon = h.CepTel
                }).ToList() ?? new List<HastaDTO>();

                return Ok(dtoList);
            }
            catch (Exception ex)
            {
                Yardimci.HataKaydet(ex);
                return StatusCode(500, "Sunucu hatası oluştu.");
            }
        }
    }
}
