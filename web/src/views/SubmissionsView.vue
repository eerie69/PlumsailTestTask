<template>
  <div class="submissions-view">
    <div class="content-container">
      <h2 class="page-title">All Submissions</h2>
      
      <!-- Search Panel -->
      <div class="search-panel">
        <div class="search-header">
          <h3>Search Submissions</h3>
        </div>
        <div class="search-form">
          <div class="field">
            <label for="searchFormName">Form Name</label>
            <InputText 
              id="searchFormName"
              v-model="searchFormName" 
              placeholder="Example: ContactForm"
              class="search-input"
            />
          </div>
          <div class="field">
            <label for="searchTerm">Search Content</label>
            <InputText 
              id="searchTerm"
              v-model="searchTerm" 
              placeholder="Enter text to search..."
              class="search-input"
            />
          </div>
          <div class="search-actions">
            <Button 
              label="Search" 
              icon="pi pi-search" 
              @click="searchSubmissions"
              class="search-button"
              :loading="loading"
            />
            <Button 
              label="Clear" 
              icon="pi pi-refresh" 
              @click="clearSearch"
              severity="secondary"
              class="clear-button"
            />
          </div>
        </div>
      </div>

      <!-- Results Info -->
      <div class="results-info" v-if="submissions.length > 0">
        <span class="results-count">Found submissions: {{ submissions.length }}</span>
      </div>

      <!-- Submissions Table -->
      <div class="table-container">
        <DataTable 
          :value="submissions" 
          :loading="loading"
          paginator 
          :rows="10"
          :rowsPerPageOptions="[5, 10, 20, 50]"
          currentPageReportTemplate="Showing {first} to {last} of {totalRecords} entries"
          emptyMessage="No submissions found"
          class="submissions-table"
          stripedRows
          showGridlines
        >
          <Column field="id" header="ID" :sortable="true" style="width: 100px">
            <template #body="{ data }">
              <span class="id-cell">{{ data.id.substring(0, 8) }}...</span>
            </template>
          </Column>
          
          <Column field="formName" header="Form" :sortable="true" style="width: 120px">
            <template #body="{ data }">
              <span class="form-name">{{ data.formName }}</span>
            </template>
          </Column>
          
          <Column field="submittedAt" header="Submission Date" :sortable="true" style="width: 150px">
            <template #body="{ data }">
              <div class="date-cell">
                <i class="pi pi-calendar date-icon"></i>
                {{ formatDate(data.submittedAt) }}
              </div>
            </template>
          </Column>
          
          <Column header="Main Information" style="min-width: 200px">
            <template #body="{ data }">
              <div class="main-info">
                <div class="info-item" v-if="data.formData.name">
                  <strong>Name:</strong> {{ data.formData.name }}
                </div>
                <div class="info-item" v-if="data.formData.email">
                  <strong>Email:</strong> {{ data.formData.email }}
                </div>
                <div class="info-item" v-if="data.formData.category">
                  <strong>Category:</strong> {{ data.formData.category }}
                </div>
                <div class="view-details">
                  <Button 
                    label="View Details" 
                    icon="pi pi-eye" 
                    @click="openDetailsModal(data)"
                    severity="secondary"
                    class="details-button"
                  />
                </div>
              </div>
            </template>
          </Column>
        </DataTable>
      </div>

      <!-- Empty State -->
      <div class="empty-state" v-if="!loading && submissions.length === 0">
        <div class="empty-icon">📭</div>
        <h3>No Submissions Found</h3>
        <p>Try adjusting your search criteria or create a new submission</p>
        <Button 
          label="Create Submission" 
          icon="pi pi-plus" 
          @click="$router.push('/')"
          class="create-button"
        />
      </div>

      <!-- Enhanced Modal Dialog for Details -->
      <Dialog 
        v-model:visible="displayModal" 
        :style="{ width: '650px', maxWidth: '95vw' }" 
        header="Submission Details"
        :modal="true"
        class="enhanced-modal"
        :breakpoints="{'960px': '75vw', '640px': '90vw'}"
      >
        <div class="modal-header" v-if="selectedSubmission">
          <div class="header-content">
            <div class="submission-badge">
              <i class="pi pi-file-text"></i>
              {{ selectedSubmission.formName }}
            </div>
            <div class="submission-date">
              <i class="pi pi-clock"></i>
              {{ formatDate(selectedSubmission.submittedAt) }}
            </div>
          </div>
        </div>

        <div class="modal-content" v-if="selectedSubmission">
          <!-- Quick Info Cards -->
          <div class="quick-info-cards">
            <div class="info-card" v-if="selectedSubmission.formData.name">
              <div class="card-icon user-icon">
                <i class="pi pi-user"></i>
              </div>
              <div class="card-content">
                <div class="card-label">Contact Person</div>
                <div class="card-value">{{ selectedSubmission.formData.name }}</div>
              </div>
            </div>
            
            <div class="info-card" v-if="selectedSubmission.formData.email">
              <div class="card-icon email-icon">
                <i class="pi pi-envelope"></i>
              </div>
              <div class="card-content">
                <div class="card-label">Email</div>
                <div class="card-value">
                  <a :href="`mailto:${selectedSubmission.formData.email}`" class="contact-link">
                    {{ selectedSubmission.formData.email }}
                  </a>
                </div>
              </div>
            </div>
            
            <div class="info-card" v-if="selectedSubmission.formData.priority">
              <div class="card-icon priority-icon">
                <i class="pi pi-flag"></i>
              </div>
              <div class="card-content">
                <div class="card-label">Priority</div>
                <div class="card-value">
                  <span :class="getPriorityClass(selectedSubmission.formData.priority)" class="priority-badge">
                    {{ formatPriority(selectedSubmission.formData.priority) }}
                  </span>
                </div>
              </div>
            </div>
          </div>

          <!-- Details Sections -->
          <div class="details-sections">
            <div class="details-section" v-if="selectedSubmission.formData.category || selectedSubmission.formData.contactMethod">
              <div class="section-header">
                <i class="pi pi-info-circle section-icon"></i>
                <h4>Submission Details</h4>
              </div>
              <div class="section-content">
                <div class="detail-row" v-if="selectedSubmission.formData.category">
                  <span class="detail-label">Category</span>
                  <span class="detail-value">{{ selectedSubmission.formData.category }}</span>
                </div>
                <div class="detail-row" v-if="selectedSubmission.formData.contactMethod">
                  <span class="detail-label">Contact Method</span>
                  <span class="detail-value">
                    <i class="pi" :class="getContactMethodIcon(selectedSubmission.formData.contactMethod)"></i>
                    {{ formatContactMethod(selectedSubmission.formData.contactMethod) }}
                  </span>
                </div>
                <div class="detail-row" v-if="selectedSubmission.formData.contactDate">
                  <span class="detail-label">Preferred Date</span>
                  <span class="detail-value">
                    <i class="pi pi-calendar"></i>
                    {{ selectedSubmission.formData.contactDate }}
                  </span>
                </div>
                <div class="detail-row" v-if="selectedSubmission.formData.agreeToTerms !== undefined">
                  <span class="detail-label">Terms Agreement</span>
                  <span class="detail-value">
                    <span class="agreement-status" :class="{ 'agreed': selectedSubmission.formData.agreeToTerms }">
                      <i class="pi" :class="selectedSubmission.formData.agreeToTerms ? 'pi-check-circle' : 'pi-times-circle'"></i>
                      {{ selectedSubmission.formData.agreeToTerms ? 'Agreed' : 'Not Agreed' }}
                    </span>
                  </span>
                </div>
              </div>
            </div>

            <div class="details-section" v-if="selectedSubmission.formData.message">
              <div class="section-header">
                <i class="pi pi-comments section-icon"></i>
                <h4>Message</h4>
              </div>
              <div class="section-content">
                <div class="message-container">
                  <div class="message-content">
                    {{ selectedSubmission.formData.message }}
                  </div>
                  <div class="message-meta">
                    <span class="char-count">{{ selectedSubmission.formData.message.length }} characters</span>
                  </div>
                </div>
              </div>
            </div>

            <div class="details-section">
              <div class="section-header">
                <i class="pi pi-database section-icon"></i>
                <h4>Technical Information</h4>
              </div>
              <div class="section-content">
                <div class="detail-row">
                  <span class="detail-label">Submission ID</span>
                  <span class="detail-value id-value">{{ selectedSubmission.id }}</span>
                </div>
                <div class="detail-row">
                  <span class="detail-label">Submission Time</span>
                  <span class="detail-value">{{ formatDateTime(selectedSubmission.submittedAt) }}</span>
                </div>
              </div>
            </div>
          </div>
        </div>       
      </Dialog>
    </div>
  </div>
</template>

<script>
import { ref, onMounted } from 'vue';
import { useRouter } from 'vue-router';
import { submissionsApi } from '../services/api';
import Dialog from 'primevue/dialog';

export default {
  name: 'SubmissionsView',
  components: {
    Dialog
  },
  setup() {
    const router = useRouter();
    const submissions = ref([]);
    const loading = ref(false);
    const searchFormName = ref('');
    const searchTerm = ref('');
    const displayModal = ref(false);
    const selectedSubmission = ref(null);

    const loadSubmissions = async () => {
        loading.value = true;
        try {
            const data = await submissionsApi.getAll();
            submissions.value = Array.isArray(data) ? data : [];
            console.log('Loaded submissions:', submissions.value);
        } catch (error) {
            console.error('Error loading submissions:', error);
            submissions.value = [];
        } finally {
            loading.value = false;
        }
    };

    const searchSubmissions = async () => {
        loading.value = true;
        try {
            const searchCriteria = {
            formName: searchFormName.value || null,
            searchTerm: searchTerm.value || null
            };
            
            console.log('Search criteria:', searchCriteria);
            
            const data = await submissionsApi.search(searchCriteria);
            submissions.value = Array.isArray(data) ? data : [];
            
            console.log('Search results:', submissions.value);
        } catch (error) {
            console.error('Error searching submissions:', error);
        } finally {
            loading.value = false;
        }
    };

    const clearSearch = () => {
      searchFormName.value = '';
      searchTerm.value = '';
      loadSubmissions();
    };

    const openDetailsModal = (submission) => {
      selectedSubmission.value = submission;
      displayModal.value = true;
    };

    const formatDate = (dateString) => {
      return new Date(dateString).toLocaleString('en-US', {
        year: 'numeric',
        month: '2-digit',
        day: '2-digit',
        hour: '2-digit',
        minute: '2-digit'
      });
    };

    const formatDateTime = (dateString) => {
      return new Date(dateString).toLocaleString('en-US', {
        year: 'numeric',
        month: 'long',
        day: 'numeric',
        hour: '2-digit',
        minute: '2-digit',
        second: '2-digit'
      });
    };

    const formatPriority = (priority) => {
      const priorityMap = {
        'high': 'High Priority',
        'medium': 'Medium Priority',
        'low': 'Low Priority'
      };
      return priorityMap[priority] || priority;
    };

    const getPriorityClass = (priority) => {
      const classMap = {
        'high': 'priority-high',
        'medium': 'priority-medium',
        'low': 'priority-low'
      };
      return classMap[priority] || 'priority-medium';
    };

    const formatContactMethod = (method) => {
      const methodMap = {
        'email': 'Email',
        'phone': 'Phone Call'
      };
      return methodMap[method] || method;
    };

    const getContactMethodIcon = (method) => {
      const iconMap = {
        'email': 'pi-envelope',
        'phone': 'pi-phone'
      };
      return iconMap[method] || 'pi-question-circle';
    };

    const contactUser = () => {
      if (selectedSubmission.value?.formData?.email) {
        window.open(`mailto:${selectedSubmission.value.formData.email}`, '_blank');
      }
    };

    onMounted(() => {
      loadSubmissions();
    });

    return {
      submissions,
      loading,
      searchFormName,
      searchTerm,
      displayModal,
      selectedSubmission,
      loadSubmissions,
      searchSubmissions,
      clearSearch,
      openDetailsModal,
      formatDate,
      formatDateTime,
      formatPriority,
      getPriorityClass,
      formatContactMethod,
      getContactMethodIcon,
      contactUser,
      router
    };
  }
}
</script>

<style scoped>
.submissions-view {
  min-height: calc(100vh - 80px);
  padding: 0;
}

.content-container {
  max-width: 1400px;
  margin: 0 auto;
  padding: 0 1rem;
}

.page-title {
  color: white;
  text-align: center;
  margin-bottom: 2rem;
  font-size: 2.5rem;
  font-weight: 700;
  text-shadow: 0 2px 8px rgba(0,0,0,0.3);
  padding-top: 1rem;
}

/* Search Panel */
.search-panel {
  background: white;
  border-radius: 12px;
  padding: 0;
  margin-bottom: 2rem;
  box-shadow: 0 4px 20px rgba(0,0,0,0.1);
  border: 1px solid #e0e0e0;
}

.search-header {
  background: linear-gradient(135deg, #667eea, #764ba2);
  color: white;
  padding: 1.5rem 2rem;
  border-radius: 12px 12px 0 0;
}

.search-header h3 {
  margin: 0;
  font-size: 1.3rem;
  font-weight: 600;
}

.search-form {
  padding: 2rem;
  display: grid;
  grid-template-columns: 1fr 1fr auto;
  gap: 1.5rem;
  align-items: end;
}

.field {
  display: flex;
  flex-direction: column;
  gap: 0.5rem;
}

.field label {
  font-weight: 600;
  color: #495057;
  font-size: 0.9rem;
}

.search-input {
  width: 100%;
}

.search-actions {
  display: flex;
  gap: 0.75rem;
  align-items: center;
}

.search-button {
  background: linear-gradient(135deg, #667eea, #764ba2);
  border: none;
  padding: 0.75rem 1.5rem;
}

.clear-button {
  padding: 0.75rem 1.5rem;
}

/* Results Info */
.results-info {
  background: #e8f4fd;
  border: 1px solid #b3d9f2;
  border-radius: 8px;
  padding: 1rem 1.5rem;
  margin-bottom: 1.5rem;
}

.results-count {
  font-weight: 600;
  color: #2c5aa0;
  font-size: 1rem;
}

/* Table Container */
.table-container {
  background: white;
  border-radius: 12px;
  overflow: hidden;
  box-shadow: 0 4px 20px rgba(0,0,0,0.1);
  border: 1px solid #e0e0e0;
}

.submissions-table {
  width: 100%;
}

/* Table Cells */
.id-cell {
  font-family: 'Courier New', monospace;
  font-size: 0.85em;
  color: #666;
  background: #f8f9fa;
  padding: 0.25rem 0.5rem;
  border-radius: 4px;
  display: inline-block;
}

.form-name {
  font-weight: 600;
  color: #2c3e50;
  background: #e8f4fd;
  padding: 0.25rem 0.75rem;
  border-radius: 20px;
  font-size: 0.9em;
}

.date-cell {
  display: flex;
  align-items: center;
  gap: 0.5rem;
  color: #666;
  font-size: 0.9em;
}

.date-icon {
  color: #667eea;
  font-size: 0.8em;
}

/* Main Info in Table */
.main-info {
  padding: 0.5rem 0;
}

.info-item {
  margin-bottom: 0.5rem;
  font-size: 0.9em;
  line-height: 1.4;
}

.info-item:last-child {
  margin-bottom: 0;
}

.info-item strong {
  color: #2c3e50;
}

.view-details {
  margin-top: 0.75rem;
}

.details-button {
  padding: 0.4rem 0.8rem;
  font-size: 0.85em;
}

/* Empty State */
.empty-state {
  text-align: center;
  padding: 4rem 2rem;
  background: white;
  border-radius: 12px;
  box-shadow: 0 4px 20px rgba(0,0,0,0.1);
}

.empty-icon {
  font-size: 4rem;
  margin-bottom: 1.5rem;
}

.empty-state h3 {
  color: #2c3e50;
  margin-bottom: 1rem;
  font-size: 1.5rem;
}

.empty-state p {
  color: #666;
  margin-bottom: 2rem;
  font-size: 1.1rem;
}

.create-button {
  background: linear-gradient(135deg, #667eea, #764ba2);
  border: none;
  padding: 0.75rem 2rem;
  font-size: 1.1rem;
}

/* Enhanced Modal Styles */
:deep(.enhanced-modal) {
  border-radius: 16px !important;
  box-shadow: 0 20px 60px rgba(0, 0, 0, 0.3) !important;
  border: none !important;
  overflow: hidden !important;
}

:deep(.enhanced-modal .p-dialog-header) {
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%) !important;
  color: white !important;
  padding: 1.5rem 2rem !important;
  border-bottom: none !important;
}

:deep(.enhanced-modal .p-dialog-title) {
  color: white !important;
  font-weight: 600 !important;
  font-size: 1.3rem !important;
}

:deep(.enhanced-modal .p-dialog-header-icons button) {
  color: white !important;
  background: rgba(255, 255, 255, 0.2) !important;
  border-radius: 50% !important;
  width: 2rem !important;
  height: 2rem !important;
  transition: all 0.3s ease !important;
}

:deep(.enhanced-modal .p-dialog-header-icons button:hover) {
  background: rgba(255, 255, 255, 0.3) !important;
  transform: scale(1.1) !important;
}

:deep(.enhanced-modal .p-dialog-content) {
  background: #f8fafc !important;
  padding: 0 !important;
  border-radius: 0 0 16px 16px !important;
}

/* Modal Header */
.modal-header {
  background: white;
  padding: 1.5rem 2rem;
  border-bottom: 1px solid #e9ecef;
}

.header-content {
  display: flex;
  justify-content: space-between;
  align-items: center;
  flex-wrap: wrap;
  gap: 1rem;
}

.submission-badge {
  background: linear-gradient(135deg, #667eea, #764ba2);
  color: white;
  padding: 0.5rem 1rem;
  border-radius: 20px;
  font-weight: 600;
  display: flex;
  align-items: center;
  gap: 0.5rem;
  font-size: 0.9rem;
}

.submission-date {
  color: #6c757d;
  font-size: 0.9rem;
  display: flex;
  align-items: center;
  gap: 0.5rem;
}

/* Quick Info Cards */
.quick-info-cards {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
  gap: 1rem;
  padding: 1.5rem 2rem;
  background: white;
  margin: 0 2rem 1.5rem 2rem;
  border-radius: 12px;
  box-shadow: 0 2px 12px rgba(0, 0, 0, 0.08);
}

.info-card {
  display: flex;
  align-items: center;
  gap: 1rem;
  padding: 1rem;
  background: #f8f9fa;
  border-radius: 10px;
  transition: all 0.3s ease;
}

.info-card:hover {
  transform: translateY(-2px);
  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.1);
}

.card-icon {
  width: 3rem;
  height: 3rem;
  border-radius: 50%;
  display: flex;
  align-items: center;
  justify-content: center;
  font-size: 1.2rem;
  flex-shrink: 0;
}

.user-icon {
  background: linear-gradient(135deg, #667eea, #764ba2);
  color: white;
}

.email-icon {
  background: linear-gradient(135deg, #4CAF50, #45a049);
  color: white;
}

.priority-icon {
  background: linear-gradient(135deg, #FF6B6B, #FF8E8E);
  color: white;
}

.card-content {
  flex: 1;
  min-width: 0;
}

.card-label {
  font-size: 0.8rem;
  color: #6c757d;
  font-weight: 600;
  margin-bottom: 0.25rem;
}

.card-value {
  font-weight: 600;
  color: #2c3e50;
  font-size: 0.9rem;
}

/* Details Sections */
.details-sections {
  padding: 0 2rem 2rem 2rem;
}

.details-section {
  background: white;
  border-radius: 12px;
  padding: 1.5rem;
  margin-bottom: 1.5rem;
  box-shadow: 0 2px 12px rgba(0, 0, 0, 0.08);
  border: 1px solid #e9ecef;
}

.details-section:last-child {
  margin-bottom: 0;
}

.section-header {
  display: flex;
  align-items: center;
  gap: 0.75rem;
  margin-bottom: 1.25rem;
  padding-bottom: 0.75rem;
  border-bottom: 2px solid #f8f9fa;
}

.section-icon {
  color: #667eea;
  font-size: 1.1rem;
}

.section-header h4 {
  color: #2c3e50;
  margin: 0;
  font-size: 1.1rem;
  font-weight: 600;
}

.section-content {
  space-y: 0.75rem;
}

.detail-row {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 0.75rem 0;
  border-bottom: 1px solid #f8f9fa;
}

.detail-row:last-child {
  border-bottom: none;
}

.detail-label {
  font-weight: 600;
  color: #495057;
  font-size: 0.9rem;
  flex: 1;
}

.detail-value {
  color: #2c3e50;
  text-align: right;
  flex: 1;
  display: flex;
  align-items: center;
  justify-content: flex-end;
  gap: 0.5rem;
  font-weight: 500;
}

.id-value {
  font-family: 'Courier New', monospace;
  font-size: 0.85rem;
  color: #6c757d;
  background: #f8f9fa;
  padding: 0.25rem 0.5rem;
  border-radius: 4px;
}

.agreement-status {
  display: flex;
  align-items: center;
  gap: 0.5rem;
  padding: 0.25rem 0.75rem;
  border-radius: 20px;
  font-size: 0.85rem;
  font-weight: 600;
}

.agreement-status.agreed {
  background: #e8f6f3;
  color: #1abc9c;
}

.agreement-status:not(.agreed) {
  background: #ffeaea;
  color: #e74c3c;
}

/* Message Container */
.message-container {
  background: #f8f9fa;
  border-radius: 8px;
  border-left: 4px solid #667eea;
  overflow: hidden;
}

.message-content {
  padding: 1.25rem;
  line-height: 1.6;
  color: #2c3e50;
  white-space: pre-wrap;
  font-size: 0.95rem;
}

.message-meta {
  background: #e9ecef;
  padding: 0.75rem 1.25rem;
  display: flex;
  justify-content: flex-end;
}

.char-count {
  font-size: 0.8rem;
  color: #6c757d;
  font-weight: 500;
}

/* Priority Badges */
.priority-badge {
  padding: 0.4rem 0.8rem;
  border-radius: 20px;
  font-size: 0.8rem;
  font-weight: 600;
  display: inline-flex;
  align-items: center;
  gap: 0.25rem;
}

.priority-high {
  background: linear-gradient(135deg, #FF6B6B, #FF8E8E);
  color: white;
}

.priority-medium {
  background: linear-gradient(135deg, #FFA726, #FFB74D);
  color: white;
}

.priority-low {
  background: linear-gradient(135deg, #66BB6A, #81C784);
  color: white;
}

/* Modal Footer */
:deep(.enhanced-modal .p-dialog-footer) {
  background: white !important;
  border-top: 1px solid #e9ecef !important;
  padding: 1.5rem 2rem !important;
  border-radius: 0 0 16px 16px !important;
}

.modal-footer {
  display: flex;
  gap: 0.75rem;
  justify-content: flex-end;
  flex-wrap: wrap;
}

.close-button {
  padding: 0.75rem 1.5rem;
}

.export-button {
  padding: 0.75rem 1.5rem;
}

.contact-button {
  background: linear-gradient(135deg, #667eea, #764ba2);
  border: none;
  padding: 0.75rem 1.5rem;
}

/* Contact Link */
.contact-link {
  color: #667eea;
  text-decoration: none;
  font-weight: 500;
  transition: color 0.3s ease;
}

.contact-link:hover {
  color: #764ba2;
  text-decoration: underline;
}

/* Responsive */
@media (max-width: 1024px) {
  .search-form {
    grid-template-columns: 1fr;
    gap: 1rem;
  }
  
  .search-actions {
    justify-content: stretch;
  }
  
  .search-button,
  .clear-button {
    flex: 1;
  }
}

@media (max-width: 768px) {
  .content-container {
    padding: 0 0.5rem;
  }
  
  .page-title {
    font-size: 2rem;
    padding: 0.5rem 0;
  }
  
  .search-panel,
  .table-container {
    margin: 0 0.5rem 1.5rem 0.5rem;
  }
  
  .search-form {
    padding: 1.5rem;
  }
  
  /* Responsive Design for Modal */
  .quick-info-cards {
    grid-template-columns: 1fr;
    margin: 1rem;
    padding: 1rem;
  }
  
  .details-sections {
    padding: 0 1rem 1rem 1rem;
  }
  
  .details-section {
    padding: 1rem;
    margin-bottom: 1rem;
  }
  
  .header-content {
    flex-direction: column;
    align-items: flex-start;
  }
  
  .detail-row {
    flex-direction: column;
    align-items: flex-start;
    gap: 0.25rem;
  }
  
  .detail-value {
    justify-content: flex-start;
    text-align: left;
  }
  
  .modal-footer {
    justify-content: stretch;
  }
  
  .modal-footer .p-button {
    flex: 1;
    min-width: 120px;
  }
}

@media (max-width: 480px) {
  .search-header {
    padding: 1rem 1.5rem;
  }
  
  .search-form {
    padding: 1rem;
  }
  
  .empty-state {
    padding: 2rem 1rem;
    margin: 0 0.5rem;
  }
  
  .details-button {
    width: 100%;
  }
  
  .info-card {
    flex-direction: column;
    text-align: center;
    gap: 0.75rem;
  }
  
  .card-content {
    text-align: center;
  }
}
</style>