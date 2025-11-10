import React, { useState } from 'react';
import { Container, Form, Button, Row, Col, Alert } from 'react-bootstrap';

import { useNavigate } from 'react-router-dom';

function PartnerAdd() {
    const navigate = useNavigate();

    const [formData, setFormData] = useState({
        firstName: '',
        lastName: '',
        address: '',
        partnerNumber: '',
        croatianPIN: '',
        partnerTypeId: 0,
        isForeign: 0,
        externalCode: null,
        gender: 0,
        createByUser: '',
        createdAtUtc: '' 
    });

    const [errors, setErrors] = useState({});
    const [isSubmitting, setIsSubmitting] = useState(false); 
    const [submitMessage, setSubmitMessage] = useState(null); 

    const isValidOIB = (oib) => {
        if (!/^\d{11}$/.test(oib)) return false;

        let temp = 10;
        for (let i = 0; i < 10; i++) {
            temp += parseInt(oib.charAt(i), 10);
            temp %= 10;
            if (temp === 0) temp = 10;
            temp *= 2;
            temp %= 11;
        }
        let control = 11 - temp;
        if (control === 10) control = 0;

        return control === parseInt(oib.charAt(10), 10);
    };


    function isValidEmail(mail) {
        const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
        return emailRegex.test(mail);
    }


    const validate = (name, value) => {
        let error = '';

        switch (name) {
            case 'firstName':
                if (!value) error = 'First Name is required.';
                else if (value.length < 2) error = 'First Name must be at least 2 characters long.';
                else if (value.length > 255) error = 'First Name must be at most 255 characters long.';
                break;
            case 'lastName':
                if (!value) error = 'Last Name is required.';
                else if (value.length < 2) error = 'Last Name must be at least 2 characters long.';
                else if (value.length > 255) error = 'Last Name must be at most 255 characters long.';
                break;
            case 'partnerNumber':
                if (!value) error = 'Partner Number is required.';
                else if (!/^\d{20}$/.test(value)) error = 'Partner Number must be exactly 20 digits.';
                break;
            case 'externalCode':
                if (value && (value.length < 10 || value.length > 20)) {
                    error = 'External Code must be between 10 and 20 characters.';
                }
                break;
            case 'croatianPIN':
                if (value && value !== '12345678901' && !isValidOIB(value)) {
                    error = 'Invalid Croatian PIN.';
                }
                break;
            case 'createByUser':
                if (!value) error = 'User e-mail is required.';
                else if (value && !isValidEmail(value))  error = 'Invalid created user e-mail.'
                break;
            case 'partnerTypeId':
                if (value === 0) error = 'Partner Type is required.';
                break;
            case 'isForeign':
                if (value === 0) error = 'Is Foreign is required.';
                break;
            case 'gender':
                if (value === 0) error = 'Gender is required.';
                break;
            default:
                break;
        }
        return error;
    };

    const handleInputChange = (e) => {
        const { name, value } = e.target;
        let finalValue = value;
        if (name === 'isForeign') {
            if (value === "0") {
                finalValue = 0;
            } else {
                finalValue = value === 'true';
            }
        } else if (name === 'partnerTypeId') {
            finalValue = parseInt(value, 10);
        }
        setFormData(prev => ({ ...prev, [name]: finalValue }));
        
        const error = validate(name, finalValue);
        setErrors(prev => ({ ...prev, [name]: error }));
    };

    const handleBlur = (e) => {
        const { name, value } = e.target;
        const error = validate(name, value);
        setErrors(prev => ({ ...prev, [name]: error }));
    };

    const handleSubmit = (e) => {
        e.preventDefault();
        const newErrors = {};
        Object.keys(formData).forEach(key => {
            const error = validate(key, formData[key]);
            if (error) {
                newErrors[key] = error;
            }
        });

        setErrors(newErrors);

        if (Object.keys(newErrors).length === 0) {
            setIsSubmitting(true); 
            setSubmitMessage(null); 

            const dataToSubmit = { ...formData };
            dataToSubmit.createdAtUtc = new Date().toISOString(); 

            fetch('https://localhost:7297/partner/', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                },
                body: JSON.stringify(dataToSubmit),
            })
            .then(response => {
                if (!response.ok) {
                    // Only call response.json() once and handle the error
                    return response.json().then(errorData => {
                        const errorMessage = errorData.error || 'Failed to add partner.';
                        console.error('Error:', errorMessage);
                        throw new Error(errorMessage);
                    });
                }
                return response.json();
            })
            .then(data => {
                setSubmitMessage({ type: 'success', text: `Partner added successfully! ID: ${data.id}` });

                setFormData({
                    firstName: '', lastName: '', address: '', partnerNumber: '', croatianPIN: '',
                    partnerTypeId: 0, isForeign: 0, externalCode: null, gender: 0, createByUser: '', createdAtUtc: ''
                });
                setErrors({}); // Clear errors

                navigate(`/partner-all?pid=${data.id}`);

            })
                .catch(error => {

                    console.log(error);

                setSubmitMessage({ type: 'error', text: `${error.message}` });
            })
            .finally(() => {
                setIsSubmitting(false);
            });
        } else {
            console.log('Form has errors:', newErrors);
        }
    };

    const Required = () => <span style={{ color: 'red' }}>*</span>;

    return (
        <Container className="mt-4">
            <h1>Add Partner</h1>
            {submitMessage && ( 
                <Alert variant={submitMessage.type === 'success' ? 'success' : 'danger'}> 
                    {submitMessage.text} 
                </Alert> 
            )}
            <Form noValidate onSubmit={handleSubmit}>
                <Form.Group as={Row} className="mb-3">
                    <Form.Label column sm={3}>First Name <Required /></Form.Label>
                    <Col sm={9}>
                        <Form.Control
                            type="text"
                            name="firstName"
                            value={formData.firstName}
                            onChange={handleInputChange}
                            onBlur={handleBlur}
                            required
                            isInvalid={!!errors.firstName}
                        />
                        <Form.Control.Feedback type="invalid">
                            {errors.firstName}
                        </Form.Control.Feedback>
                    </Col>
                </Form.Group>

                <Form.Group as={Row} className="mb-3">
                    <Form.Label column sm={3}>Last Name <Required /></Form.Label>
                    <Col sm={9}>
                        <Form.Control
                            type="text"
                            name="lastName"
                            value={formData.lastName}
                            onChange={handleInputChange}
                            onBlur={handleBlur}
                            required
                            isInvalid={!!errors.lastName}
                        />
                        <Form.Control.Feedback type="invalid">
                            {errors.lastName}
                        </Form.Control.Feedback>
                    </Col>
                </Form.Group>

                <Form.Group as={Row} className="mb-3">
                    <Form.Label column sm={3}>Address</Form.Label>
                    <Col sm={9}>
                        <Form.Control
                            type="text"
                            name="address"
                            value={formData.address}
                            onChange={handleInputChange}
                        />
                    </Col>
                </Form.Group>

                <Form.Group as={Row} className="mb-3">
                    <Form.Label column sm={3}>Partner Number <Required /></Form.Label>
                    <Col sm={9}>
                        <Form.Control
                            type="text"
                            name="partnerNumber"
                            value={formData.partnerNumber}
                            onChange={handleInputChange}
                            onBlur={handleBlur}
                            required
                            isInvalid={!!errors.partnerNumber}
                        />
                        <Form.Control.Feedback type="invalid">
                            {errors.partnerNumber}
                        </Form.Control.Feedback>
                    </Col>
                </Form.Group>

                <Form.Group as={Row} className="mb-3">
                    <Form.Label column sm={3}>Croatian PIN</Form.Label>
                    <Col sm={9}>
                        <Form.Control
                            type="text"
                            name="croatianPIN"
                            value={formData.croatianPIN}
                            onChange={handleInputChange}
                            onBlur={handleBlur}
                            isInvalid={!!errors.croatianPIN}
                        />
                        <Form.Control.Feedback type="invalid">
                            {errors.croatianPIN}
                        </Form.Control.Feedback>
                    </Col>
                </Form.Group>

                <Form.Group as={Row} className="mb-3">
                    <Form.Label column sm={3}>Partner Type <Required /></Form.Label>
                    <Col sm={9}>
                        <Form.Select
                            name="partnerTypeId"
                            value={formData.partnerTypeId}
                            onChange={handleInputChange}
                            required
                            isInvalid={!!errors.partnerTypeId}
                            className="custom-select"
                        >
                            <option value="0">Select</option>
                            <option value={1}>Personal</option>
                            <option value={2}>Legal</option>
                        </Form.Select>
                        <Form.Control.Feedback type="invalid">
                            {errors.partnerTypeId}
                        </Form.Control.Feedback>
                    </Col>
                </Form.Group>

                <Form.Group as={Row} className="mb-3">
                    <Form.Label column sm={3}>Is Foreign <Required /></Form.Label>
                    <Col sm={9}>
                        <Form.Select
                            name="isForeign"
                            value={formData.isForeign}
                            onChange={handleInputChange}
                            required
                            isInvalid={!!errors.isForeign}
                            className="custom-select"
                        >
                            <option value="0">Select</option>
                            <option value={false}>No</option>
                            <option value={true}>Yes</option>
                        </Form.Select>
                        <Form.Control.Feedback type="invalid">
                            {errors.isForeign}
                        </Form.Control.Feedback>
                    </Col>
                </Form.Group>

                <Form.Group as={Row} className="mb-3">
                    <Form.Label column sm={3}>External Code</Form.Label>
                    <Col sm={9}>
                        <Form.Control
                            type="text"
                            name="externalCode"
                            value={formData.externalCode}
                            onChange={handleInputChange}
                            onBlur={handleBlur}
                            isInvalid={!!errors.externalCode}
                        />
                        <Form.Control.Feedback type="invalid">
                            {errors.externalCode}
                        </Form.Control.Feedback>
                    </Col>
                </Form.Group>

                <Form.Group as={Row} className="mb-3">
                    <Form.Label column sm={3}>Gender <Required /></Form.Label>
                    <Col sm={9}>
                        <Form.Select
                            name="gender"
                            value={formData.gender}
                            onChange={handleInputChange}
                            required
                            isInvalid={!!errors.gender}
                            className="custom-select"
                        >
                            <option value="0">Select</option>
                            <option value="M">Male</option>
                            <option value="F">Female</option>
                            <option value="N">N/A</option>
                        </Form.Select>
                        <Form.Control.Feedback type="invalid">
                            {errors.gender}
                        </Form.Control.Feedback>
                    </Col>
                </Form.Group>

                <Form.Group as={Row} className="mb-3">
                    <Form.Label column sm={3}>Created by User <Required /></Form.Label>
                    <Col sm={9}>
                        <Form.Control
                            type="email"
                            name="createByUser"
                            value={formData.createByUser}
                            onChange={handleInputChange}
                            onBlur={handleBlur}
                            required
                            isInvalid={!!errors.createByUser}
                            placeholder={formData.createByUser ? "" : "user.address@mail.com"}
                        />
                        <Form.Control.Feedback type="invalid">
                            {errors.createByUser}
                        </Form.Control.Feedback>
                    </Col>
                </Form.Group>

                <Button variant="primary" type="submit" disabled={isSubmitting}>
                    {isSubmitting ? 'Submitting...' : 'Submit'}
                </Button>
            </Form>
        </Container>
    );
}

export default PartnerAdd;