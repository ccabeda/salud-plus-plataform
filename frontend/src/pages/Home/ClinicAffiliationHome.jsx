import Footer from '../../components/Footer/Footer';
import HomeClinicModal from './components/HomeClinicModal';
import HomeHero from './components/HomeHero';
import HomeInfoSection from './components/HomeInfoSection';
import HomeMailModal from './components/HomeMailModal';
import HomeStepsSection from './components/HomeStepsSection';
import HomeVirtualSection from './components/HomeVirtualSection';
import useClinicAffiliationHome from './hooks/useClinicAffiliationHome';
import './ClinicAffiliationHome.css';

export default function ClinicAffiliationHome() {
  const {
    affiliationSteps,
    requiredDocuments,
    virtualOptions,
    showMailForm,
    contactModal,
    clinics,
    mailErrors,
    mailStatus,
    mailForm,
    handleMailFormChange,
    handleMailFormSubmit,
    handleVirtualAction,
    handleCloseMailForm,
    handleCloseContactModal,
    getContactModalContent,
  } = useClinicAffiliationHome();

  return (
    <main className="home-page">
      <HomeHero />
      <HomeStepsSection steps={affiliationSteps} />
      <HomeVirtualSection virtualOptions={virtualOptions} onVirtualAction={handleVirtualAction} />
      <HomeInfoSection requiredDocuments={requiredDocuments} />
      <Footer />

      {showMailForm && (
        <HomeMailModal
          clinics={clinics}
          mailForm={mailForm}
          mailErrors={mailErrors}
          mailStatus={mailStatus}
          onChange={handleMailFormChange}
          onSubmit={handleMailFormSubmit}
          onClose={handleCloseMailForm}
        />
      )}

      {contactModal && (
        <HomeClinicModal
          clinics={clinics}
          content={getContactModalContent()}
          onClose={handleCloseContactModal}
        />
      )}
    </main>
  );
}
