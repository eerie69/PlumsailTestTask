<template>
  <div class="home-view">
    <div class="form-wrapper">
      <div class="form-header">
        <h1 class="form-main-title">Contact Form</h1>
        <p class="form-subtitle">Fill out the form below and we'll contact you as soon as possible</p>
      </div>
      
      <div class="form-container">
        <div class="form-card">
          <!-- Progress Steps -->
          <div class="form-progress">
            <div class="progress-steps">
              <div class="step active" v-for="step in 3" :key="step">
                <div class="step-number">{{ step }}</div>
                <div class="step-label">{{ getStepLabel(step) }}</div>
              </div>
            </div>
          </div>

          <Message v-if="errorMessage" severity="error" :closable="true" @close="errorMessage = ''" class="form-message">
            {{ errorMessage }}
          </Message>

          <Message v-if="successMessage" severity="success" :closable="true" @close="successMessage = ''" class="form-message">
            {{ successMessage }}
          </Message>
          
          <form @submit.prevent="submitForm" class="p-fluid form-content">
            <!-- Personal Information Section -->
            <div class="form-section">
              <div class="section-header">
                <i class="pi pi-user section-icon"></i>
                <h3>Personal Information</h3>
              </div>
              
              <div class="section-fields">
                <!-- Text Input -->
                <div class="field">
                  <label for="name" class="field-label">
                    Full Name 
                    <span class="required-star">*</span>
                  </label>
                  <InputText 
                    id="name"
                    v-model="form.name" 
                    placeholder="Enter your full name"
                    :class="{ 'p-invalid': errors.name }"
                    class="field-control"
                  />
                  <small class="p-error field-error" v-if="errors.name">
                    <i class="pi pi-exclamation-circle"></i>
                    {{ errors.name }}
                  </small>
                </div>

                <!-- Email Input -->
                <div class="field">
                  <label for="email" class="field-label">
                    Email 
                    <span class="required-star">*</span>
                  </label>
                  <InputText 
                    id="email"
                    v-model="form.email" 
                    placeholder="your.email@example.com"
                    :class="{ 'p-invalid': errors.email }"
                    class="field-control"
                  />
                  <small class="p-error field-error" v-if="errors.email">
                    <i class="pi pi-exclamation-circle"></i>
                    {{ errors.email }}
                  </small>
                </div>
              </div>
            </div>

            <!-- Contact Details Section -->
            <div class="form-section">
              <div class="section-header">
                <i class="pi pi-phone section-icon"></i>
                <h3>Contact Details</h3>
              </div>
              
              <div class="section-fields">
                <!-- Dropdown -->
                <div class="field inquiry-dropdowns">
                  <label for="category" class="field-label">
                    Inquiry Category 
                    <span class="required-star">*</span>
                  </label>
                  <Dropdown 
                    id="category"
                    v-model="form.category" 
                    :options="categories" 
                    placeholder="Select category"
                    :class="{ 'p-invalid': errors.category }"
                    class="field-control"
                  />
                  <small class="p-error field-error" v-if="errors.category">
                    <i class="pi pi-exclamation-circle"></i>
                    {{ errors.category }}
                  </small>
                </div>

                <!-- Date Picker -->
                <div class="field">
                  <label for="contactDate" class="field-label">
                    Preferred Contact Date 
                    <span class="required-star">*</span>
                  </label>
                  <Calendar 
                    id="contactDate"
                    v-model="form.contactDate" 
                    :minDate="minDate"
                    dateFormat="dd.mm.yy"
                    placeholder="dd.mm.yyyy"
                    :class="{ 'p-invalid': errors.contactDate }"
                    class="field-control"
                    showIcon
                  />
                  <small class="p-error field-error" v-if="errors.contactDate">
                    <i class="pi pi-exclamation-circle"></i>
                    {{ errors.contactDate }}
                  </small>
                </div>

                <!-- Radio Buttons -->
                <div class="field full-width">
                  <label class="field-label">
                    Preferred Contact Method 
                    <span class="required-star">*</span>
                  </label>
                  <div class="radio-group">
                    <div 
                      v-for="method in contactMethods" 
                      :key="method.value"
                      class="radio-card"
                      :class="{ 'selected': form.contactMethod === method.value }"
                      @click="form.contactMethod = method.value"
                    >
                      <div class="radio-icon">{{ method.icon }}</div>
                      <div class="radio-content">
                        <div class="radio-label">{{ method.label }}</div>
                        <div class="radio-description">{{ method.description }}</div>
                      </div>
                      <RadioButton 
                        v-model="form.contactMethod" 
                        :value="method.value" 
                        :inputId="method.value"
                        class="radio-input"
                      />
                    </div>
                  </div>
                  <small class="p-error field-error" v-if="errors.contactMethod">
                    <i class="pi pi-exclamation-circle"></i>
                    {{ errors.contactMethod }}
                  </small>
                </div>

                <!-- Priority Dropdown -->
                <div class="field inquiry-dropdowns">
                  <label for="priority" class="field-label">Inquiry Priority</label>
                  <Dropdown 
                    id="priority"
                    v-model="form.priority" 
                    :options="priorities" 
                    optionLabel="label"
                    optionValue="value"
                    placeholder="Select priority"
                    class="field-control"
                  />
                </div>
              </div>
            </div>

            <!-- Message Section -->
            <div class="form-section">
              <div class="section-header">
                <i class="pi pi-comment section-icon"></i>
                <h3>Your Message</h3>
              </div>
              
              <div class="section-fields">
                <!-- Textarea -->
                <div class="field full-width">
                  <label for="message" class="field-label">
                    Message 
                    <span class="required-star">*</span>
                  </label>
                  <Textarea 
                    id="message"
                    v-model="form.message" 
                    rows="5" 
                    placeholder="Describe your issue, question or suggestion in detail..."
                    :class="{ 'p-invalid': errors.message }"
                    class="field-control textarea-control"
                    autoResize
                  />
                  <div class="textarea-footer">
                    <span class="char-count" :class="{ 'warning': form.message.length > 490 }">
                      {{ form.message.length }}/500
                    </span>
                  </div>
                  <small class="p-error field-error" v-if="errors.message">
                    <i class="pi pi-exclamation-circle"></i>
                    {{ errors.message }}
                  </small>
                </div>

                <!-- Checkbox -->
                <div class="field full-width checkbox-field">
                  <div class="checkbox-card" :class="{ 'error': errors.agreeToTerms }">
                    <Checkbox 
                      v-model="form.agreeToTerms" 
                      inputId="agree"
                      :binary="true"
                      :class="{ 'p-invalid': errors.agreeToTerms }"
                    />
                    <label for="agree" class="checkbox-label">
                      I agree with the 
                      <a href="#" class="link">privacy policy</a>
                      and 
                      <a href="#" class="link">personal data processing</a>
                      *
                    </label>
                  </div>
                  <small class="p-error field-error" v-if="errors.agreeToTerms">
                    <i class="pi pi-exclamation-circle"></i>
                    {{ errors.agreeToTerms }}
                  </small>
                </div>
              </div>
            </div>

            <!-- Submit Button -->
            <div class="form-actions">
              <Button 
                type="submit" 
                label="Submit Form" 
                icon="pi pi-send"
                :loading="loading"
                class="submit-button"
              />
              <Button 
                label="Clear Form" 
                icon="pi pi-refresh"
                @click="resetForm"
                severity="secondary"
                class="clear-button"
                outlined
              />
            </div>
          </form>
        </div>

        <!-- Form Sidebar -->
        <div class="form-sidebar">
          <div class="sidebar-card">
            <h4>📞 Need Help?</h4>
            <p>Our support team is available:</p>
            <ul class="contact-info">
              <li><i class="pi pi-clock"></i> Mon-Fri: 9:00-18:00</li>
              <li><i class="pi pi-phone"></i> +1 (555) 123-4567</li>
              <li><i class="pi pi-envelope"></i> support@example.com</li>
            </ul>
          </div>
          
          <div class="sidebar-card">
            <h4>What's Next?</h4>
            <ol class="process-steps">
              <li>We receive your submission</li>
              <li>Contact you via chosen method</li>
              <li>Resolve your inquiry</li>
              <li>Provide follow-up report</li>
            </ol>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import { ref, inject, onMounted } from 'vue';
import { submissionsApi } from '../services/api';

export default {
  name: 'HomeView',
  setup() {
    const showSuccess = inject('showSuccess');
    const loading = ref(false);
    const errorMessage = ref('');
    const successMessage = ref('');
    
    const form = ref({
      name: '',
      email: '',
      category: null,
      contactDate: null,
      contactMethod: null,
      priority: 'medium',
      agreeToTerms: false,
      message: ''
    });

    const errors = ref({});

    const categories = ref([
      'Technical Support',
      'Billing Question', 
      'Partnership Proposal',
      'Complaint',
      'Other'
    ]);

    const priorities = ref([
      { label: '🔴 High', value: 'high' },
      { label: '🟡 Medium', value: 'medium' },
      { label: '🟢 Low', value: 'low' }
    ]);

    const contactMethods = ref([
      { 
        value: 'email', 
        label: 'Email', 
        description: 'Response within 24 hours',
        icon: '📧'
      },
      { 
        value: 'phone', 
        label: 'Phone', 
        description: 'Call during business hours',
        icon: '📞'
      }
    ]);

    const minDate = ref(new Date());

    const getStepLabel = (step) => {
      const labels = ['Information', 'Contacts', 'Message'];
      return labels[step - 1] || '';
    };

    const validateForm = () => {
      errors.value = {};
      
      if (!form.value.name.trim()) {
        errors.value.name = 'Full name is required';
      } else if (form.value.name.trim().length < 2) {
        errors.value.name = 'Full name must be at least 2 characters';
      }
      
      if (!form.value.email.trim()) {
        errors.value.email = 'Email is required';
      } else if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(form.value.email)) {
        errors.value.email = 'Please enter a valid email address';
      }
      
      if (!form.value.category) {
        errors.value.category = 'Please select inquiry category';
      }
      
      if (!form.value.contactDate) {
        errors.value.contactDate = 'Please select preferred contact date';
      }
      
      if (!form.value.contactMethod) {
        errors.value.contactMethod = 'Please select preferred contact method';
      }
      
      if (!form.value.agreeToTerms) {
        errors.value.agreeToTerms = 'Your consent with data processing is required';
      }
      
      if (!form.value.message.trim()) {
        errors.value.message = 'Message is required';
      } else if (form.value.message.trim().length < 10) {
        errors.value.message = 'Message must be at least 10 characters';
      } else if (form.value.message.trim().length > 500) {
        errors.value.message = 'Message must not exceed 500 characters';
      }
      
      return Object.keys(errors.value).length === 0;
    };

  const submitForm = async () => {
    if (!validateForm()) {
      return;
    }

    loading.value = true;
    errorMessage.value = '';

    try {
      // Prepare data for submission
      const submissionData = {
        formName: 'ContactForm',
        formData: {
          name: form.value.name,
          email: form.value.email,
          category: form.value.category,
          contactDate: form.value.contactDate ? form.value.contactDate.toISOString().split('T')[0] : null,
          contactMethod: form.value.contactMethod,
          priority: form.value.priority,
          agreeToTerms: form.value.agreeToTerms,
          message: form.value.message
        }
      };

      console.log('Sending data:', submissionData);

      const result = await submissionsApi.create(submissionData);
      
      console.log('Response:', result);
      
      successMessage.value = '✅ Your submission has been sent successfully! We will contact you shortly.';
      resetForm();
      
    } catch (error) {
      console.error('Submission error:', error);
      if (error.response?.data) {
        errorMessage.value = `❌ Error: ${error.response.data}`;
      } else if (error.code === 'NETWORK_ERROR' || error.code === 'ECONNREFUSED') {
        errorMessage.value = '❌ Could not connect to server. Please ensure backend is running on port 5138.';
      } else {
        errorMessage.value = '❌ An error occurred while submitting the form. Please try again.';
      }
    } finally {
      loading.value = false;
    }
  };

    const resetForm = () => {
      form.value = {
        name: '',
        email: '',
        category: null,
        contactDate: null,
        contactMethod: null,
        priority: 'medium',
        agreeToTerms: false,
        message: ''
      };
      errors.value = {};
    };

    onMounted(() => {
      minDate.value = new Date();
    });

    return {
      form,
      errors,
      categories,
      priorities,
      contactMethods,
      minDate,
      loading,
      errorMessage,
      successMessage,
      submitForm,
      resetForm,
      getStepLabel
    };
  }
}
</script>

<style scoped>
/* Reset and base styles */
.home-view {
  min-height: calc(100vh - 80px);
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  padding: 1rem;
  box-sizing: border-box;
}

.form-wrapper {
  max-width: 1400px;
  margin: 0 auto;
  width: 100%;
}

.form-header {
  text-align: center;
  margin-bottom: 2rem;
  padding: 0 1rem;
}

.header-icon {
  font-size: 3rem;
  margin-bottom: 1rem;
}

.form-main-title {
  color: white;
  font-size: clamp(2rem, 4vw, 3rem);
  font-weight: 700;
  margin-bottom: 1rem;
  text-shadow: 0 4px 8px rgba(0,0,0,0.3);
  line-height: 1.2;
  word-wrap: break-word;
}

.form-subtitle {
  color: rgba(255, 255, 255, 0.9);
  font-size: clamp(1rem, 2vw, 1.3rem);
  max-width: 600px;
  margin: 0 auto;
  line-height: 1.6;
}

/* Form Layout */
.form-container {
  display: grid;
  grid-template-columns: 1fr 350px;
  gap: 1.5rem;
  align-items: start;
  width: 100%;
}

.form-card {
  background: white;
  border-radius: 16px;
  padding: clamp(1.5rem, 3vw, 2.5rem);
  box-shadow: 0 10px 40px rgba(0,0,0,0.1);
  width: 100%;
  box-sizing: border-box;
  overflow: hidden;
}

.form-content {
  width: 100%;
}

/* Progress Steps */
.form-progress {
  margin-bottom: 2rem;
  width: 100%;
}

.progress-steps {
  display: flex;
  justify-content: space-between;
  position: relative;
  width: 100%;
  max-width: 400px;
  margin: 0 auto;
}

.progress-steps::before {
  content: '';
  position: absolute;
  top: 25px;
  left: 15%;
  right: 15%;
  height: 3px;
  background: #e9ecef;
  z-index: 1;
}

.step {
  display: flex;
  flex-direction: column;
  align-items: center;
  position: relative;
  z-index: 2;
  flex: 1;
  min-width: 0;
}

.step-number {
  width: 40px;
  height: 40px;
  border-radius: 50%;
  background: #667eea;
  color: white;
  display: flex;
  align-items: center;
  justify-content: center;
  font-weight: 600;
  font-size: 1rem;
  margin-bottom: 0.5rem;
  box-shadow: 0 4px 12px rgba(102, 126, 234, 0.4);
  flex-shrink: 0;
}

.step-label {
  font-size: 0.8rem;
  font-weight: 600;
  color: #2c3e50;
  text-align: center;
  word-wrap: break-word;
  max-width: 80px;
}

/* Messages */
.form-message {
  margin-bottom: 1.5rem;
  width: 100%;
  box-sizing: border-box;
}

/* Form Sections */
.form-section {
  margin-bottom: 2rem;
  padding-bottom: 1.5rem;
  border-bottom: 2px solid #f8f9fa;
  width: 100%;
}

.form-section:last-of-type {
  border-bottom: none;
  margin-bottom: 0;
}

.section-header {
  display: flex;
  align-items: center;
  gap: 1rem;
  margin-bottom: 1.5rem;
  flex-wrap: wrap;
}

.section-icon {
  background: linear-gradient(135deg, #667eea, #764ba2);
  color: white;
  width: 40px;
  height: 40px;
  border-radius: 10px;
  display: flex;
  align-items: center;
  justify-content: center;
  font-size: 1rem;
  flex-shrink: 0;
}

.section-header h3 {
  color: #2c3e50;
  font-size: 1.3rem;
  font-weight: 600;
  margin: 0;
  line-height: 1.3;
}

/* Section Fields */
.section-fields {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(250px, 1fr));
  gap: 1.25rem;
  width: 100%;
}

/* Fields */
.field {
  display: flex;
  flex-direction: column;
  gap: 0.5rem;
  width: 100%;
  min-width: 0;
}

.full-width {
  grid-column: 1 / -1;
}

.field-label {
  font-weight: 600;
  color: #2c3e50;
  font-size: 0.9rem;
  display: flex;
  align-items: center;
  gap: 0.25rem;
  line-height: 1.3;
}

.required-star {
  color: #e74c3c;
  font-size: 1.1em;
}

/* Field Controls */
.field-control {
  width: 100% !important;
  max-width: 100%;
  box-sizing: border-box;
}

.textarea-control {
  resize: vertical;
  min-height: 120px;
  max-height: 300px;
}

.field-error {
  display: flex;
  align-items: center;
  gap: 0.5rem;
  font-size: 0.8rem;
  margin-top: 0.25rem;
  color: #e74c3c;
  line-height: 1.3;
}

/* Radio Cards */
.radio-group {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
  gap: 1rem;
  width: 100%;
}

.radio-card {
  border: 2px solid #e9ecef;
  border-radius: 10px;
  padding: 1.25rem;
  cursor: pointer;
  transition: all 0.3s ease;
  display: flex;
  align-items: flex-start;
  gap: 0.75rem;
  position: relative;
  width: 100%;
  box-sizing: border-box;
}

.radio-card:hover {
  border-color: #667eea;
  transform: translateY(-1px);
}

.radio-card.selected {
  border-color: #667eea;
  background: #f8f9ff;
  box-shadow: 0 4px 12px rgba(102, 126, 234, 0.1);
}

.radio-icon {
  font-size: 1.5rem;
  flex-shrink: 0;
  margin-top: 0.25rem;
}

.radio-content {
  flex: 1;
  min-width: 0;
}

.radio-label {
  font-weight: 600;
  color: #2c3e50;
  margin-bottom: 0.25rem;
  line-height: 1.3;
}

.radio-description {
  font-size: 0.8rem;
  color: #6c757d;
  line-height: 1.4;
}

.radio-input {
  position: absolute;
  top: 1rem;
  right: 1rem;
}

/* Checkbox Card */
.checkbox-card {
  border: 2px solid #e9ecef;
  border-radius: 10px;
  padding: 1.25rem;
  display: flex;
  align-items: flex-start;
  gap: 0.75rem;
  transition: border-color 0.3s ease;
  width: 100%;
  box-sizing: border-box;
}

.checkbox-card.error {
  border-color: #e74c3c;
}

.checkbox-label {
  color: #495057;
  line-height: 1.4;
  margin: 0;
  font-size: 0.9rem;
}

.link {
  color: #667eea;
  text-decoration: none;
  font-weight: 500;
}

.link:hover {
  text-decoration: underline;
}

/* Textarea Footer */
.textarea-footer {
  display: flex;
  justify-content: flex-end;
  margin-top: 0.5rem;
}

.char-count {
  font-size: 0.8rem;
  color: #6c757d;
}

.char-count.warning {
  color: #e74c3c;
  font-weight: 600;
}

/* Form Actions */
.form-actions {
  display: flex;
  gap: 1rem;
  margin-top: 2rem;
  padding-top: 1.5rem;
  border-top: 2px solid #f8f9fa;
  width: 100%;
  flex-wrap: wrap;
}

.submit-button {
  flex: 1;
  background: linear-gradient(135deg, #667eea, #764ba2);
  border: none;
  padding: 1rem 1.5rem;
  font-size: 1rem;
  font-weight: 600;
  min-width: 200px;
}

.clear-button {
  padding: 1rem 1.5rem;
  font-size: 1rem;
  min-width: 150px;
}

/* Sidebar */
.form-sidebar {
  display: flex;
  flex-direction: column;
  gap: 1.25rem;
  width: 100%;
}

.sidebar-card {
  background: white;
  border-radius: 12px;
  padding: 1.5rem;
  box-shadow: 0 8px 25px rgba(0,0,0,0.1);
  width: 100%;
  box-sizing: border-box;
}

.sidebar-card h4 {
  color: #2c3e50;
  margin-bottom: 1rem;
  font-size: 1.1rem;
  font-weight: 600;
  line-height: 1.3;
}

.contact-info {
  list-style: none;
  padding: 0;
  margin: 0;
}

.contact-info li {
  display: flex;
  align-items: center;
  gap: 0.75rem;
  padding: 0.5rem 0;
  color: #495057;
  font-size: 0.9rem;
  line-height: 1.3;
}

.contact-info i {
  color: #667eea;
  width: 16px;
  flex-shrink: 0;
}

.process-steps {
  list-style: none;
  padding: 0;
  margin: 0;
  counter-reset: step;
}

.process-steps li {
  counter-increment: step;
  padding: 0.75rem 0 0.75rem 2.2rem;
  position: relative;
  color: #495057;
  border-bottom: 1px solid #f8f9fa;
  font-size: 0.9rem;
  line-height: 1.4;
}

.process-steps li:last-child {
  border-bottom: none;
}

.process-steps li::before {
  content: counter(step);
  position: absolute;
  left: 0;
  top: 50%;
  transform: translateY(-50%);
  width: 26px;
  height: 26px;
  background: #667eea;
  color: white;
  border-radius: 50%;
  display: flex;
  align-items: center;
  justify-content: center;
  font-size: 0.8rem;
  font-weight: 600;
}

/* Responsive Design */
@media (max-width: 1200px) {
  .form-container {
    grid-template-columns: 1fr;
    gap: 1.5rem;
  }
  
  .form-sidebar {
    order: -1;
    max-width: 600px;
    margin: 0 auto;
  }
}

@media (max-width: 768px) {
  .home-view {
    padding: 0.5rem;
  }
  
  .form-header {
    margin-bottom: 1.5rem;
  }
  
  .form-card {
    padding: 1.25rem;
    border-radius: 12px;
  }
  
  .section-fields {
    grid-template-columns: 1fr;
    gap: 1rem;
  }
  
  .radio-group {
    grid-template-columns: 1fr;
  }
  
  .form-actions {
    flex-direction: column;
  }
  
  .submit-button,
  .clear-button {
    min-width: 100%;
    width: 100%;
  }
  
  .progress-steps::before {
    display: none;
  }
  
  .progress-steps {
    flex-direction: column;
    gap: 1rem;
    max-width: 300px;
  }
  
  .step {
    flex-direction: row;
    gap: 1rem;
    text-align: left;
  }
  
  .step-label {
    text-align: left;
    max-width: none;
  }
}

@media (max-width: 480px) {
  .form-card {
    padding: 1rem;
    border-radius: 10px;
  }
  
  .section-header {
    flex-direction: column;
    text-align: center;
    gap: 0.75rem;
  }
  
  .radio-card {
    padding: 1rem;
    flex-direction: column;
    text-align: center;
  }
  
  .radio-icon {
    margin-top: 0;
  }
  
  .checkbox-card {
    padding: 1rem;
  }
  
  .sidebar-card {
    padding: 1.25rem;
  }
  
  .progress-steps {
    max-width: 250px;
  }
}

/* Prevent horizontal overflow */
* {
  max-width: 100%;
}

.form-wrapper,
.form-container,
.form-card,
.form-content {
  max-width: 100%;
  overflow-x: hidden;
}

/* Стили для выпадающих списков - исправление черного текста */
:deep(.p-dropdown) {
  background: white !important;
  color: #2c3e50 !important;
  border: 1px solid #ced4da !important;
  border-radius: 8px !important;
  transition: all 0.3s ease !important;
}

:deep(.p-dropdown .p-dropdown-label) {
  background: white !important;
  color: #2c3e50 !important;
  padding: 0.75rem !important;
}

:deep(.p-dropdown .p-dropdown-trigger) {
  background: white !important;
  color: #6c757d !important;
  width: 2.5rem !important;
}

:deep(.p-dropdown-panel) {
  background: white !important;
  border: 1px solid #ced4da !important;
  box-shadow: 0 4px 12px rgba(0,0,0,0.1) !important;
  border-radius: 8px !important;
}

:deep(.p-dropdown-items) {
  background: white !important;
  color: #2c3e50 !important;
  padding: 0.5rem !important;
}

:deep(.p-dropdown-item) {
  background: white !important;
  color: #2c3e50 !important;
  padding: 0.75rem 1rem !important;
  margin: 2px 0 !important;
  border-radius: 4px !important;
  transition: all 0.2s ease !important;
}

:deep(.p-dropdown-item:hover) {
  background: #f8f9fa !important;
  color: #2c3e50 !important;
}

:deep(.p-dropdown-item.p-highlight) {
  background: #667eea !important;
  color: white !important;
}

:deep(.p-dropdown:not(.p-disabled):hover) {
  border-color: #667eea !important;
}

:deep(.p-dropdown:not(.p-disabled).p-focus) {
  box-shadow: 0 0 0 2px rgba(102, 126, 234, 0.2) !important;
  border-color: #667eea !important;
}

/* Специальные стили для Inquiry Category и Inquiry Priority */
.inquiry-dropdowns :deep(.p-dropdown) {
  background: linear-gradient(135deg, #ffffff, #f8f9fa) !important;
  border: 2px solid #e9ecef !important;
  border-radius: 10px !important;
  transition: all 0.3s ease !important;
}

.inquiry-dropdowns :deep(.p-dropdown:hover) {
  border-color: #667eea !important;
  transform: translateY(-1px);
  box-shadow: 0 4px 12px rgba(102, 126, 234, 0.1) !important;
}

.inquiry-dropdowns :deep(.p-dropdown.p-focus) {
  border-color: #667eea !important;
  box-shadow: 0 0 0 3px rgba(102, 126, 234, 0.1) !important;
}

/* Стили для иконок эмодзи в выпадающих списках приоритета */
:deep(.p-dropdown-item) .priority-emoji {
  font-size: 1rem;
  margin-right: 0.5rem;
}
</style>