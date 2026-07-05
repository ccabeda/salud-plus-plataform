import { useEffect, useState } from 'react';
import { apiConfig } from '../config/apiConfig';
import {
  coreDisciplineIds,
  disciplineColors,
  disciplineIcons,
  getAuthToken,
  getResponseItems,
  getResponseProfessionals,
} from '../services/secretaryDashboardService';

export default function useSecretaryDirectory(triggerAlert) {
  const [specialtiesList, setSpecialtiesList] = useState([]);
  const [specialityOptions, setSpecialityOptions] = useState([]);
  const [doctorsList, setDoctorsList] = useState([]);
  const [selectedSpecialtyId, setSelectedSpecialtyId] = useState('');
  const [selectedSpecialityId, setSelectedSpecialityId] = useState('');
  const [selectedDoctorId, setSelectedDoctorId] = useState('');

  useEffect(() => {
    const token = getAuthToken();

    if (!token) {
      setTimeout(() => triggerAlert('Iniciá sesión para cargar disciplinas y médicos.', 'danger'), 0);
      return;
    }

    const headers = {
      Authorization: `Bearer ${token}`
    };

    fetch(`${apiConfig.userApiUrl}/disciplines?pageSize=100`, { headers })
      .then(res => {
        if (res.status === 401) {
          throw new Error('Tu sesión venció. Cerrá sesión e ingresá nuevamente.');
        }

        if (res.status === 403) {
          throw new Error('No tenés permisos para cargar disciplinas y médicos.');
        }

        if (!res.ok) {
          throw new Error('Error loading disciplines');
        }

        return res.json();
      })
      .then(async data => {
        const disciplines = getResponseItems(data)
          .map(discipline => ({
            id: String(discipline.id ?? discipline.Id),
            name: discipline.name ?? discipline.Name
          }))
          .filter(discipline => coreDisciplineIds.includes(discipline.id))
          .sort((a, b) => Number(a.id) - Number(b.id))
          .map((discipline, index) => ({
            ...discipline,
            icon: disciplineIcons[index % disciplineIcons.length],
            color: disciplineColors[index % disciplineColors.length]
          }));

        const specialitiesResponse = await fetch(`${apiConfig.userApiUrl}/specialities?pageSize=100`, { headers });
        const specialitiesData = specialitiesResponse.ok
          ? await specialitiesResponse.json()
          : { items: [] };
        const specialities = getResponseItems(specialitiesData)
          .map(speciality => ({
            id: String(speciality.id ?? speciality.Id),
            disciplineId: String(speciality.disciplineId ?? speciality.DisciplineId),
            name: speciality.name ?? speciality.Name
          }))
          .filter(speciality => coreDisciplineIds.includes(speciality.disciplineId))
          .sort((a, b) => Number(a.disciplineId) - Number(b.disciplineId));

        const doctorsByDiscipline = await Promise.all(
          disciplines.map(async discipline => {
            const idsResponse = await fetch(`${apiConfig.userApiUrl}/professionals/ids?disciplineId=${discipline.id}`, { headers });

            if (!idsResponse.ok) {
              return [];
            }

            const idsData = await idsResponse.json();
            const professionals = getResponseProfessionals(idsData);

            return Promise.all(
              professionals.map(async professional => {
                const professionalId = professional.professionalId ?? professional.ProfessionalId;
                const detailResponse = await fetch(`${apiConfig.userApiUrl}/professionals/${professionalId}`, { headers });

                if (!detailResponse.ok) {
                  return null;
                }

                const detail = await detailResponse.json();

                return {
                  id: String(detail.professionalId ?? detail.ProfessionalId),
                  name: `${detail.name ?? detail.Name} ${detail.surname ?? detail.Surname}`.trim(),
                  specialtyId: String(detail.disciplineId ?? detail.DisciplineId ?? discipline.id),
                  disciplineId: String(detail.disciplineId ?? detail.DisciplineId ?? discipline.id),
                  specialityId: String(detail.specialityId ?? detail.SpecialityId)
                };
              })
            );
          })
        );

        const doctors = doctorsByDiscipline.flat().filter(Boolean);
        const firstDiscipline = disciplines[0];
        const firstSpeciality = firstDiscipline
          ? specialities.find(speciality => speciality.disciplineId === firstDiscipline.id)
          : null;
        const firstDoctor = firstDiscipline
          ? doctors.find(doctor => (
            doctor.disciplineId === firstDiscipline.id &&
            (!firstSpeciality || doctor.specialityId === firstSpeciality.id)
          ))
          : null;

        setSpecialtiesList(disciplines);
        setSpecialityOptions(specialities);
        setDoctorsList(doctors);
        setSelectedSpecialtyId(firstDiscipline?.id ?? '');
        setSelectedSpecialityId(firstSpeciality?.id ?? '');
        setSelectedDoctorId(firstDoctor?.id ?? '');
      })
      .catch(error => triggerAlert(error.message || 'No se pudieron cargar disciplinas y médicos.', 'danger'));
  }, [triggerAlert]);

  const handleSpecialtyChange = (disciplineId) => {
    const firstSpeciality = specialityOptions.find(speciality => speciality.disciplineId === disciplineId);
    const firstDoctor = doctorsList.find(doctor => (
      doctor.disciplineId === disciplineId &&
      (!firstSpeciality || doctor.specialityId === firstSpeciality.id)
    ));

    setSelectedSpecialtyId(disciplineId);
    setSelectedSpecialityId(firstSpeciality?.id ?? '');
    setSelectedDoctorId(firstDoctor?.id ?? '');
  };

  const handleSpecialityChange = (specialityId) => {
    const firstDoctor = doctorsList.find(doctor => (
      doctor.disciplineId === selectedSpecialtyId &&
      doctor.specialityId === specialityId
    ));

    setSelectedSpecialityId(specialityId);
    setSelectedDoctorId(firstDoctor?.id ?? '');
  };

  const filteredSpecialities = specialityOptions.filter(speciality => speciality.disciplineId === selectedSpecialtyId);
  const filteredDoctors = doctorsList.filter(doctor => (
    doctor.disciplineId === selectedSpecialtyId &&
    (!selectedSpecialityId || doctor.specialityId === selectedSpecialityId)
  ));
  const selectedDoctor = doctorsList.find(doctor => doctor.id === selectedDoctorId);
  const selectedDiscipline = specialtiesList.find(speciality => speciality.id === selectedSpecialtyId);
  const selectedSpeciality = specialityOptions.find(speciality => speciality.id === selectedSpecialityId);

  return {
    specialtiesList,
    doctorsList,
    selectedSpecialtyId,
    selectedSpecialityId,
    selectedDoctorId,
    setSelectedDoctorId,
    filteredSpecialities,
    filteredDoctors,
    selectedDoctor,
    selectedDiscipline,
    selectedSpeciality,
    handleSpecialtyChange,
    handleSpecialityChange,
  };
}
