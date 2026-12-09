mergeInto(LibraryManager.library, {
  IsMobileOrTabletBrowser: function () {
    if (typeof navigator === 'undefined') {
      return 0;
    }

    var ua = navigator.userAgent || navigator.vendor || window.opera || '';
    if (/android|webos|iphone|ipad|ipod|blackberry|iemobile|opera mini|tablet/i.test(ua)) {
      return 1;
    }

    // iPadOS 13+ Safari thường gửi userAgent giống Macintosh nhưng có cảm ứng đa điểm
    if (/macintosh/i.test(ua) && navigator.maxTouchPoints && navigator.maxTouchPoints > 1) {
      return 1;
    }

    return 0;
  }
});
