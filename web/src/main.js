import { createApp } from 'vue'
import App from './App.vue'
import router from './router'

// PrimeVue 4 с новой структурой
import PrimeVue from 'primevue/config';
import Aura from '@primevue/themes/aura';
import 'primeicons/primeicons.css'

const app = createApp(App);

// Настройка PrimeVue со светлой темой Aura
app.use(PrimeVue, {
    theme: {
        preset: Aura,
        options: {
            dark: false
        }
    }
});

app.use(router);

// Импортируем и регистрируем компоненты
import InputText from 'primevue/inputtext'
import Dropdown from 'primevue/dropdown'
import Calendar from 'primevue/calendar'
import RadioButton from 'primevue/radiobutton'
import Checkbox from 'primevue/checkbox'
import Textarea from 'primevue/textarea'
import Button from 'primevue/button'
import DataTable from 'primevue/datatable'
import Column from 'primevue/column'
import Dialog from 'primevue/dialog'
import Message from 'primevue/message'

app.component('InputText', InputText)
app.component('Dropdown', Dropdown)
app.component('Calendar', Calendar)
app.component('RadioButton', RadioButton)
app.component('Checkbox', Checkbox)
app.component('Textarea', Textarea)
app.component('Button', Button)
app.component('DataTable', DataTable)
app.component('Column', Column)
app.component('Dialog', Dialog)
app.component('Message', Message)

app.mount('#app')