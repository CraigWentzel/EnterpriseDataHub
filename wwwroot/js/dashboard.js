let allWorkflows = [];

function el(tag, className, text) {
    const node = document.createElement(tag);
    if (className) node.className = className;
    if (text !== undefined) node.textContent = text;
    return node;
}

function openModal(id) {
    document.getElementById(id).classList.add('open');
}

function closeModal(id) {
    document.getElementById(id).classList.remove('open');
}

async function loadAll() {
    await Promise.all([loadDashboard(), loadDefinitions()]);
}

async function loadDashboard() {
    const res = await fetch('/api/workflows/dashboard');
    const data = await res.json();

    document.getElementById('kpiPending').textContent = data.summary.outstandingCount;
    document.getElementById('kpiEscalated').textContent = data.summary.escalatedCount;
    document.getElementById('kpiApproved').textContent = data.summary.approvedCount;
    document.getElementById('kpiRejected').textContent = data.summary.rejectedCount;

    allWorkflows = data.allWorkflows || [];
    renderTable();
}

async function loadDefinitions() {
    const container = document.getElementById('definitionsContainer');
    try {
        const res = await fetch('/api/workflow-admin/definitions');
        if (!res.ok) {
            container.textContent = 'Admin endpoint returned HTTP ' + res.status;
            return;
        }
        const raw = await res.json();
        const defs = Array.isArray(raw) ? raw : (raw.value || new Array());

        // Dynamically build the Workflow Type dropdown inside #submitForm if missing
        let entitySelect = document.getElementById('entityType');
        if (!entitySelect) {
            const form = document.getElementById('submitForm');
            const firstGroup = form ? form.querySelector('.form-group') : null;
            if (firstGroup) {
                firstGroup.innerHTML = '';
                const lbl = el('label', '', 'Workflow Type');
                lbl.htmlFor = 'entityType';
                entitySelect = document.createElement('select');
                entitySelect.id = 'entityType';
                entitySelect.required = true;
                firstGroup.appendChild(lbl);
                firstGroup.appendChild(entitySelect);
            }
        }

        const adminDefSelect = document.getElementById('adminDefId');

        if (entitySelect) entitySelect.innerHTML = '';
        if (adminDefSelect) adminDefSelect.innerHTML = '';
        container.innerHTML = '';

        defs.forEach(d => {
            if (entitySelect) {
                const opt1 = el('option', '', `${d.workflowName} (${d.entityType})`);
                opt1.value = d.entityType;
                entitySelect.appendChild(opt1);
            }

            if (adminDefSelect) {
                const opt2 = el('option', '', d.workflowName);
                opt2.value = d.workflowDefinitionID;
                adminDefSelect.appendChild(opt2);
            }

            const box = el('div', 'rule-box');
            const title = el('div', 'rule-title');
            title.appendChild(el('span', '', d.workflowName));
            title.appendChild(el('span', 'badge badge-rejected', d.entityType));
            box.appendChild(title);

            const ul = el('ul', 'rule-list');
            (d.stages || new Array()).forEach(s => {
                const li = el(
                    'li',
                    '',
                    `#${s.sequenceOrder} ${s.approverRole} — >= R${Number(s.minAmountThreshold).toLocaleString()} (${s.escalationHours}h SLA)`
                );
                ul.appendChild(li);
            });
            box.appendChild(ul);
            container.appendChild(box);
        });
    } catch (err) {
        container.textContent = 'Error: ' + err.message;
    }
}

function renderTable() {
    const filter = document.getElementById('statusFilter').value;
    const tbody = document.getElementById('workflowTableBody');
    tbody.innerHTML = '';

    const filtered = filter === 'ALL'
        ? allWorkflows
        : allWorkflows.filter(w => w.status === filter);

    filtered.forEach(w => {
        const tr = el('tr');

        const tdRef = el('td');
        tdRef.appendChild(el('strong', '', w.referenceNumber));
        tr.appendChild(tdRef);

        tr.appendChild(el('td', '', w.workflowName));
        tr.appendChild(el('td', '', `R ${Number(w.amount).toLocaleString('en-ZA', { minimumFractionDigits: 2 })}`));
        tr.appendChild(el('td', '', w.currentStage));

        const tdRole = el('td');
        tdRole.appendChild(el('strong', '', w.whoNeedsToApprove));
        tr.appendChild(tdRole);

        const tdStatus = el('td');
        tdStatus.appendChild(el('span', `badge badge-${w.status.toLowerCase()}`, w.status));
        tr.appendChild(tdStatus);

        const tdActions = el('td', 'actions-cell');
        const btnGroup = el('div', 'action-group');

        if (w.status === 'Pending' || w.status === 'Escalated') {
            const btnApp = el('button', 'btn btn-sm btn-approve', 'Approve');
            btnApp.type = 'button';
            btnApp.onclick = () => decideWorkflow(w.workflowInstanceID, 'approve', w.whoNeedsToApprove);
            btnGroup.appendChild(btnApp);

            const btnRej = el('button', 'btn btn-sm btn-reject', 'Reject');
            btnRej.type = 'button';
            btnRej.onclick = () => decideWorkflow(w.workflowInstanceID, 'reject', w.whoNeedsToApprove);
            btnGroup.appendChild(btnRej);
        }

        const btnHist = el('button', 'btn btn-sm btn-history', 'History');
        btnHist.type = 'button';
        btnHist.onclick = () => showHistory(w.workflowInstanceID);
        btnGroup.appendChild(btnHist);

        tdActions.appendChild(btnGroup);
        tr.appendChild(tdActions);
        tbody.appendChild(tr);
    });
}

async function submitWorkflow(e) {
    e.preventDefault();
    const payload = {
        entityType: document.getElementById('entityType').value,
        referenceNumber: document.getElementById('referenceNumber').value,
        amount: parseFloat(document.getElementById('amount').value),
        submittedBy: document.getElementById('submittedBy').value
    };

    const res = await fetch('/api/workflows/submit', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(payload)
    });
    const data = await res.json();

    const feedback = document.getElementById('submitFeedback');
    feedback.innerHTML = '';

    const box = el('div', 'alert-box');
    box.appendChild(el('strong', '', data.message));

    if (res.ok && data.calculatedApprovalRoute) {
        const ul = el('ul', 'rule-list');
        ul.style.marginTop = '6px';
        data.calculatedApprovalRoute.forEach(r => ul.appendChild(el('li', '', r)));
        box.appendChild(ul);
        document.getElementById('referenceNumber').value = '';
        document.getElementById('amount').value = '';
        await loadDashboard();
    }
    feedback.appendChild(box);
}

async function decideWorkflow(id, action, roleName) {
    const approver = prompt(`Enter approver name (${roleName}):`, `Craig (${roleName})`);
    if (!approver) return;

    const comments = prompt(
        `Optional comments for ${action}:`,
        action === 'approve' ? 'Approved via Dashboard' : 'Rejected via Dashboard'
    );

    const res = await fetch(`/api/workflows/${id}/${action}`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ actionBy: approver, comments })
    });
    const data = await res.json();
    alert(data.message);
    await loadDashboard();
}

function showHistory(id) {
    const wf = allWorkflows.find(w => w.workflowInstanceID === id);
    if (!wf) return;

    document.getElementById('historyModalTitle').textContent =
        `Audit Trail — ${wf.referenceNumber} (R ${Number(wf.amount).toLocaleString()})`;

    const body = document.getElementById('historyModalBody');
    body.innerHTML = '';

    wf.history.forEach(h => {
        const item = el('div', 'timeline-item');
        item.appendChild(el('strong', '', `${h.action} — ${h.stageName}`));
        item.appendChild(el('div', '', `By: ${h.actionBy} (${new Date(h.actionDate).toLocaleString()})`));
        if (h.comments) item.appendChild(el('div', '', h.comments));
        body.appendChild(item);
    });

    openModal('historyModal');
}

async function addAdminStage(e) {
    e.preventDefault();
    const payload = {
        workflowDefinitionID: parseInt(document.getElementById('adminDefId').value),
        sequenceOrder: parseInt(document.getElementById('adminSeq').value),
        stageName: document.getElementById('adminStageName').value,
        approverRole: document.getElementById('adminRole').value,
        minAmountThreshold: parseFloat(document.getElementById('adminThreshold').value),
        escalationHours: parseInt(document.getElementById('adminSla').value)
    };

    const res = await fetch('/api/workflow-admin/stages', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(payload)
    });

    if (res.ok) {
        closeModal('addStageModal');
        await loadDefinitions();
    } else {
        alert('Error adding stage');
    }
}

document.addEventListener('DOMContentLoaded', () => {
    document.getElementById('submitForm').addEventListener('submit', submitWorkflow);
    document.getElementById('addStageForm').addEventListener('submit', addAdminStage);
    document.getElementById('statusFilter').addEventListener('change', renderTable);
    loadAll();
});