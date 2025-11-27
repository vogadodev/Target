import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { LoginModel } from '../../Models/login-model';
import { LoginService } from '../../Services/login-service';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-login',
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './login.html',
  styleUrl: './login.scss',
})
export class Login implements OnInit {
  form!: FormGroup;
  userLogin!: LoginModel;
  showPassword = false;
  loading = false;

  constructor(private formBuilder: FormBuilder, private loginService: LoginService) {}
  ngOnInit(): void {
    this.form = this.montarForm();
  }

  montarForm(): FormGroup {
    return this.formBuilder.group({
      email: [''],
      password: [''],
    });
  }

  onSubmit() {
    if (this.form.invalid) return;

    this.loading = true;

    this.loginService.login(this.form.value).subscribe({
      next: () => {
        this.loading = false;
        // redirecionar após login
        window.location.href = '/loanding-dashboard';
      },
      error: (err) => {
        window.location.href = '/loanding-dashboard';
        this.loading = false;
        console.error(err);
      },
    });
  }

  togglePassword() {
    this.showPassword = !this.showPassword;
  }
}
