/**
 * Booking form – client-side UX: set min dates, validate checkout > checkin.
 * Complements server-side validation.
 */
(function () {
  'use strict';

  const checkin = document.getElementById('CheckInDate');
  const checkout = document.getElementById('CheckOutDate');

  if (!checkin || !checkout) return;

  function setMinCheckout() {
    var checkinVal = checkin.value;
    if (checkinVal) {
      checkout.min = checkinVal;
      var checkoutVal = checkout.value;
      if (checkoutVal && checkoutVal <= checkinVal) {
        var next = new Date(checkinVal);
        next.setDate(next.getDate() + 1);
        checkout.value = next.toISOString().slice(0, 10);
      }
    }
  }

  function setMinCheckin() {
    var today = new Date().toISOString().slice(0, 10);
    checkin.min = today;
  }

  setMinCheckin();
  setMinCheckout();

  checkin.addEventListener('change', setMinCheckout);
})();
