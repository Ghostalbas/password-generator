import { Component, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { PasswordService } from '../../services/password.service';

@Component({
  selector: 'app-password-generator',
  imports: [FormsModule, CommonModule],
  templateUrl: './password-generator.component.html',
  styleUrl: './password-generator.component.scss'
})
export class PasswordGeneratorComponent {
  protected readonly title = signal('Password Generator');

  length = signal(10);
  includeUpper = signal(true);
  includeLower = signal(true);
  includeNumbers = signal(true);
  includeSymbols = signal(true);
  minNumbers = signal(1);
  minSpecialChars = signal(1);
  generatedPassword = signal('');
  copySuccess = signal(false);

  constructor(private passwordService: PasswordService) {}

  generatePassword() {
    this.passwordService.generatePassword({
      length: this.length(),
      includeUpper: this.includeUpper(),
      includeLower: this.includeLower(),
      includeNumbers: this.includeNumbers(),
      includeSymbols: this.includeSymbols(),
      minNumbers: this.minNumbers(),
      minSpecialChars: this.minSpecialChars()
    }).subscribe({
      next: (password) => this.generatedPassword.set(password),
      error: (err) => this.generatedPassword.set('Error generating password: ' + err.message)
    });
  }

  copyToClipboard() {
    navigator.clipboard.writeText(this.generatedPassword()).then(() => {
      this.copySuccess.set(true);
      setTimeout(() => this.copySuccess.set(false), 2000);
    });
  }
}
