function show(id) {
  document.getElementById(id).classList.add("show");
}

function hide(id) {
  document.getElementById(id).classList.remove("show");
}

function validateForm() {

  const name = document.getElementById("name").value.trim();
  const email = document.getElementById("email").value.trim();
  const phone = document.getElementById("phone").value.trim();
  const job = document.getElementById("job").value;
  const resume = document.getElementById("resume").files[0];
  const message = document.getElementById("message").value.trim();

  hide("err-name");
  hide("err-email");
  hide("err-phone");
  hide("err-job");
  hide("err-resume");
  hide("err-msg");

  let valid = true;

  if (!name) { show("err-name"); valid = false; }
  if (!email || !/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(email)) { show("err-email"); valid = false; }
  if (!phone || phone.length !== 10 || isNaN(phone)) { show("err-phone"); valid = false; }
  if (!job) { show("err-job"); valid = false; }
  if (!resume) { show("err-resume"); valid = false; }
  if (!message) { show("err-msg"); valid = false; }
  if (valid) {

  document.getElementById("theForm").style.display = "none";

  document.getElementById("successMsg").classList.add("show");

}
}