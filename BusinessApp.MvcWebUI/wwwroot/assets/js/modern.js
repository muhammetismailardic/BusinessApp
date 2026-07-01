document.addEventListener('DOMContentLoaded', function () {
  document.querySelectorAll('a[href="#"]').forEach(function (link) {
    link.addEventListener('click', function (event) {
      var isControl = link.classList.contains('carousel-control-prev') || link.classList.contains('carousel-control-next');
      if (!isControl) {
        event.preventDefault();
      }
    });
  });

  var backToTop = document.querySelector('.back-to-top');
  if (backToTop) {
    backToTop.addEventListener('click', function (event) {
      event.preventDefault();
      window.scrollTo({ top: 0, behavior: 'smooth' });
    });
  }

  function isMobileCallDevice() {
    return window.matchMedia('(max-width: 767px)').matches || /Android|iPhone|iPad|iPod|IEMobile|Opera Mini/i.test(navigator.userAgent);
  }

  function showCallNotice(phone) {
    var notice = document.querySelector('.call-copy-notice');
    if (!notice) {
      notice = document.createElement('div');
      notice.className = 'call-copy-notice';
      notice.setAttribute('role', 'status');
      document.body.appendChild(notice);
    }

    notice.textContent = 'Telefon numarası kopyalandı: ' + phone;
    notice.classList.add('is-visible');

    window.clearTimeout(notice.hideTimer);
    notice.hideTimer = window.setTimeout(function () {
      notice.classList.remove('is-visible');
    }, 2600);
  }

  document.querySelectorAll('.js-call-link').forEach(function (link) {
    link.addEventListener('click', function (event) {
      if (isMobileCallDevice()) {
        return;
      }

      event.preventDefault();
      var phone = link.dataset.phone || link.textContent.trim();

      if (navigator.clipboard && navigator.clipboard.writeText) {
        navigator.clipboard.writeText(phone).finally(function () {
          showCallNotice(phone);
        });
        return;
      }

      showCallNotice(phone);
    });
  });
});
