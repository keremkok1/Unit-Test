using HesapMakinesiUygulamasi;
using Xunit;

namespace HesapMakinesiUygulamasi.Tests
{
    public class HesapMakinesiTests
    {
        private readonly HesapMakinesi _hm = new HesapMakinesi();

        [Fact]
        public void Topla_DogruSonucMu()
        {
            int sonuc = _hm.Topla(5, 3);
            Assert.Equal(8, sonuc);
        }

        [Fact]
        public void Cikar_DogruSonucMu()
        {
            int sonuc = _hm.Cikar(10, 4);
            Assert.True(sonuc == 6);
        }

        [Fact]
        public void Carp_DogruSonucMu()
        {
            int sonuc = _hm.Carp(3, 5);
            Assert.Equal(15, sonuc);
        }

        [Fact]
        public void Bol_DogruSonucMu()
        {
            double sonuc = _hm.Bol(10, 2);
            Assert.False(sonuc == 4);
        }

     
    }
}
