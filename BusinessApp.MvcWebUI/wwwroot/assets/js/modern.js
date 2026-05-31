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
});
