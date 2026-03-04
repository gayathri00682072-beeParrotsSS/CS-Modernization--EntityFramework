import { useState } from 'react';
import { useNavigate, Link } from 'react-router-dom';
import { useForm } from 'react-hook-form';
import { authService } from '../services/cricketSocialService';
import { useAuthStore } from '../store/slices/authStore';
import type { RegisterRequest } from '../types';

type TabType = 'email' | 'mobile';
type Step = 'details' | 'otp' | 'password';

export default function RegisterPage() {
  const navigate = useNavigate();
  const loginStore = useAuthStore((s) => s.login);
  const [error, setError] = useState('');
  const [activeTab, setActiveTab] = useState<TabType>('email');
  const [step, setStep] = useState<Step>('details');
  const [countryCode, setCountryCode] = useState('+1');
  const [otpValue, setOtpValue] = useState('');
  const [pendingPhoneNumber, setPendingPhoneNumber] = useState('');
  const { register, handleSubmit, getValues, formState: { isSubmitting } } = useForm<RegisterRequest>();

  const handleContinue = async () => {
    setError('');
    if (activeTab === 'email') {
      setStep('password');
      return;
    }

    try {
      const raw = (getValues('phoneNumber') || '').replace(/\D/g, '');
      if (!raw) {
        setError('Please enter a mobile number.');
        return;
      }

      const phoneNumber = `${countryCode}${raw}`;
      await authService.sendPhoneOtp(phoneNumber);
      setPendingPhoneNumber(phoneNumber);
      setStep('otp');
    } catch {
      setError('Failed to send OTP. Check SMS provider settings and try again.');
    }
  };

  const handleVerifyPhoneOtp = async () => {
    setError('');
    try {
      await authService.verifyPhoneOtp(pendingPhoneNumber, otpValue);
      setStep('password');
    } catch {
      setError('Invalid OTP.');
    }
  };

  const onSubmit = async (data: RegisterRequest) => {
    try {
      setError('');
      const res = await authService.register(data);
      loginStore(res.data.token, res.data.user);
      navigate('/dashboard');
    } catch (err: unknown) {
      const msg = (err as { response?: { data?: { error?: string } } })?.response?.data?.error || 'Registration failed.';
      setError(msg);
    }
  };

  return (
    <div
      className="min-h-screen flex items-center justify-center bg-cover bg-center relative"
      style={{ backgroundImage: 'url(/images/bg_homepage.jpg)' }}
    >
      <div className="absolute inset-0 bg-black/60" />

      <Link to="/" className="absolute top-6 left-6 z-20 flex items-center gap-2">
        <img src="/images/cs-logo.png" alt="CricketSocial" className="h-10" />
        <span className="text-white font-bold text-xl">CricketSocial</span>
      </Link>

      <div className="relative z-10 w-full max-w-md mx-4 animate-fade-in">
        <div className="bg-white rounded-2xl shadow-2xl overflow-hidden">
          {/* Header */}
          <div className="bg-brand-green p-6 text-center">
            <img src="/images/cs-logo.png" alt="" className="h-12 mx-auto mb-2" />
            <h1 className="text-2xl font-bold text-white">Create Account</h1>
            <p className="text-green-200 text-sm mt-1">
              {step === 'details' && 'Fill in your details to get started'}
              {step === 'otp' && 'Verify your mobile number'}
              {step === 'password' && 'Set your password'}
            </p>
          </div>

          <div className="p-8">
            {error && (
              <div className="bg-red-50 border border-red-200 text-red-600 p-3 rounded-lg mb-4 text-sm">{error}</div>
            )}

            {step === 'details' && (
              <>
                {/* Tabs: Email / Mobile */}
                <div className="flex mb-6 bg-gray-100 rounded-lg p-1">
                  <button
                    onClick={() => setActiveTab('email')}
                    className={`flex-1 py-2.5 text-sm font-semibold rounded-md transition-all ${
                      activeTab === 'email' ? 'bg-brand-green text-white shadow-sm' : 'text-gray-600 hover:text-gray-800'
                    }`}
                  >
                    📧 Use My Email
                  </button>
                  <button
                    onClick={() => setActiveTab('mobile')}
                    className={`flex-1 py-2.5 text-sm font-semibold rounded-md transition-all ${
                      activeTab === 'mobile' ? 'bg-brand-green text-white shadow-sm' : 'text-gray-600 hover:text-gray-800'
                    }`}
                  >
                    📱 Use My Mobile
                  </button>
                </div>

                <form className="space-y-4">
                  <div className="grid grid-cols-2 gap-4">
                    <div>
                      <label className="block text-sm font-medium text-gray-700 mb-1.5">First Name</label>
                      <input
                        {...register('firstName', { required: true })}
                        className="input-field"
                        placeholder="John"
                      />
                    </div>
                    <div>
                      <label className="block text-sm font-medium text-gray-700 mb-1.5">Last Name</label>
                      <input
                        {...register('lastName', { required: true })}
                        className="input-field"
                        placeholder="Doe"
                      />
                    </div>
                  </div>

                  {activeTab === 'email' ? (
                    <div>
                      <label className="block text-sm font-medium text-gray-700 mb-1.5">Email Address</label>
                      <input
                        type="email"
                        {...register('email', { required: activeTab === 'email' })}
                        className="input-field"
                        placeholder="you@example.com"
                      />
                    </div>
                  ) : (
                    <div>
                      <label className="block text-sm font-medium text-gray-700 mb-1.5">Mobile Number</label>
                      <div className="flex gap-2">
                        <select className="input-field w-24 text-sm" value={countryCode} onChange={(e) => setCountryCode(e.target.value)}>
                          <option>+1</option>
                          <option>+91</option>
                          <option>+44</option>
                          <option>+61</option>
                        </select>
                        <input
                          type="tel"
                          {...register('phoneNumber', { required: activeTab === 'mobile' })}
                          className="input-field flex-1"
                          placeholder="(555) 123-4567"
                        />
                      </div>
                    </div>
                  )}

                  <button
                    type="button"
                    onClick={handleContinue}
                    className="w-full btn-primary py-3 text-lg"
                  >
                    {activeTab === 'mobile' ? 'SEND OTP' : 'CONTINUE'}
                  </button>
                </form>
              </>
            )}

            {step === 'otp' && (
              <div className="space-y-5">
                <div className="text-center mb-2">
                  <div className="w-16 h-16 bg-green-100 rounded-full flex items-center justify-center mx-auto mb-4">
                    <svg className="w-8 h-8 text-brand-green" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                      <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M3 8l7.89 5.26a2 2 0 002.22 0L21 8M5 19h14a2 2 0 002-2V7a2 2 0 00-2-2H5a2 2 0 00-2 2v10a2 2 0 002 2z" />
                    </svg>
                  </div>
                  <p className="text-gray-600 text-sm">Enter the OTP sent to {pendingPhoneNumber}</p>
                </div>
                <div>
                  <label className="block text-sm font-medium text-gray-700 mb-1.5 text-center">Enter Verification Code</label>
                  <input
                    type="text"
                    value={otpValue}
                    onChange={(e) => setOtpValue(e.target.value.replace(/\D/g, '').slice(0, 6))}
                    className="input-field text-center text-3xl tracking-[0.5em] font-mono"
                    maxLength={6}
                    placeholder="------"
                    autoFocus
                  />
                </div>
                <button onClick={handleVerifyPhoneOtp} className="w-full btn-primary py-3 text-lg">
                  Verify & Continue
                </button>
              </div>
            )}

            {step === 'password' && (
              <form onSubmit={handleSubmit(onSubmit)} className="space-y-5">
                <div className="text-center mb-2">
                  <div className="w-16 h-16 bg-green-100 rounded-full flex items-center justify-center mx-auto mb-4">
                    <svg className="w-8 h-8 text-brand-green" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                      <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M5 13l4 4L19 7" />
                    </svg>
                  </div>
                  <p className="text-brand-green font-semibold">Now create your password</p>
                </div>
                <div>
                  <label className="block text-sm font-medium text-gray-700 mb-1.5">Create Password</label>
                  <input
                    type="password"
                    {...register('password', { required: true, minLength: 8 })}
                    className="input-field"
                    placeholder="Minimum 8 characters"
                  />
                </div>
                <button type="submit" disabled={isSubmitting} className="w-full btn-primary py-3 text-lg">
                  {isSubmitting ? (
                    <span className="flex items-center justify-center gap-2">
                      <svg className="animate-spin w-5 h-5" fill="none" viewBox="0 0 24 24"><circle className="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" strokeWidth="4" /><path className="opacity-75" fill="currentColor" d="M4 12a8 8 0 018-8V0C5.373 0 0 5.373 0 12h4z" /></svg>
                      Creating Account...
                    </span>
                  ) : 'Create Account'}
                </button>
              </form>
            )}

            <div className="mt-6 text-center">
              <p className="text-sm text-gray-500">
                Already have an account?{' '}
                <Link to="/login" className="text-brand-green font-semibold hover:underline">
                  Sign In
                </Link>
              </p>
            </div>
          </div>
        </div>
      </div>
    </div>
  );
}
