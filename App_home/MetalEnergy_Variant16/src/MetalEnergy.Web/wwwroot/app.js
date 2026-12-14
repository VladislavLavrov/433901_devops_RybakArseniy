const form = document.getElementById("calculation-form");
const formMessage = document.getElementById("form-message");
const resultPanel = document.getElementById("result-panel");
const historyBody = document.getElementById("history-body");
const dbStatus = document.getElementById("db-status");
const refreshButton = document.getElementById("refresh-button");
const numberFormat = new Intl.NumberFormat("ru-RU", { maximumFractionDigits: 3 });

function formatNumber(value) { return numberFormat.format(Number(value)); }

async function checkHealth() {
  try {
    const response = await fetch("/api/health");
    if (!response.ok) throw new Error("Сервис базы данных недоступен");
    const data = await response.json();
    dbStatus.textContent = `База данных: ${data.database}`;
    dbStatus.className = "status ok";
  } catch (error) {
    dbStatus.textContent = error.message;
    dbStatus.className = "status error";
  }
}

function showResult(item) {
  document.getElementById("metal-heat").textContent = formatNumber(item.metalHeatMj);
  document.getElementById("fuel-energy").textContent = formatNumber(item.fuelEnergyMj);
  document.getElementById("specific-energy").textContent = formatNumber(item.specificEnergyMjPerTon);
  document.getElementById("efficiency").textContent = formatNumber(item.efficiencyPercent);
  document.getElementById("losses").textContent = formatNumber(item.estimatedLossMj);
  resultPanel.hidden = false;
}

function addCell(row, value) {
  const cell = document.createElement("td");
  cell.textContent = value;
  row.appendChild(cell);
}

async function loadHistory() {
  const response = await fetch("/api/calculations");
  if (!response.ok) throw new Error("Не удалось загрузить историю расчётов");
  const items = await response.json();
  historyBody.replaceChildren();

  if (items.length === 0) {
    const row = document.createElement("tr");
    const cell = document.createElement("td");
    cell.colSpan = 7;
    cell.className = "empty";
    cell.textContent = "Записи пока отсутствуют.";
    row.appendChild(cell);
    historyBody.appendChild(row);
    return;
  }

  for (const item of items) {
    const row = document.createElement("tr");
    addCell(row, item.id);
    addCell(row, new Date(item.createdAt).toLocaleString("ru-RU"));
    addCell(row, formatNumber(item.chargeMassKg));
    addCell(row, formatNumber(Number(item.finalTempC) - Number(item.initialTempC)));
    addCell(row, formatNumber(item.fuelConsumptionM3));
    addCell(row, formatNumber(item.efficiencyPercent));
    addCell(row, formatNumber(item.specificEnergyMjPerTon));
    historyBody.appendChild(row);
  }
}

form.addEventListener("submit", async (event) => {
  event.preventDefault();
  formMessage.textContent = "";
  const submitButton = form.querySelector('button[type="submit"]');
  submitButton.disabled = true;
  const values = Object.fromEntries(new FormData(form).entries());
  for (const key of Object.keys(values)) values[key] = Number(values[key]);

  try {
    const response = await fetch("/api/calculations", {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify(values)
    });
    const body = await response.json().catch(() => ({}));
    if (!response.ok) {
      const validationMessages = body.errors ? Object.values(body.errors).flat().join(" ") : "";
      throw new Error(validationMessages || body.detail || body.title || "Ошибка выполнения расчёта");
    }
    showResult(body);
    await loadHistory();
    formMessage.style.color = "#146c43";
    formMessage.textContent = `Расчёт №${body.id} сохранён в базе данных.`;
  } catch (error) {
    formMessage.style.color = "#a52822";
    formMessage.textContent = error.message;
  } finally {
    submitButton.disabled = false;
  }
});

refreshButton.addEventListener("click", () => {
  loadHistory().catch(error => {
    formMessage.style.color = "#a52822";
    formMessage.textContent = error.message;
  });
});

checkHealth();
loadHistory().catch(error => { formMessage.textContent = error.message; });
