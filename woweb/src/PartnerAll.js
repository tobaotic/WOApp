import React, { useState, useEffect } from 'react';
import { Container, Table, Modal, Button, Form, Alert } from 'react-bootstrap';
import { Link, useLocation } from 'react-router-dom';

function PartnerAll() {
    const [partners, setPartners] = useState([]);
    const [showModal, setShowModal] = useState(false);
    const [selectedPartner, setSelectedPartner] = useState(null);
    const [selectedPolicies, setSelectedPolicies] = useState(null);
    const [showAddPolicyModal, setShowAddPolicyModal] = useState(false);
    const [policyPartnerId, setPolicyPartnerId] = useState(null);
    const [policyPartnerName, setPolicyPartnerName] = useState('');
    const [newPolicy, setNewPolicy] = useState({ policyNumber: '', policyAmount: '' });
    const [policyErrors, setPolicyErrors] = useState({ policyNumber: '', policyAmount: '' });
    const [notification, setNotification] = useState({ show: false, message: '', variant: '' });
    const [isSaving, setIsSaving] = useState(false);
    const [highlightedPartnerId, setHighlightedPartnerId] = useState(null);
    const location = useLocation();

    useEffect(() => {
        const params = new URLSearchParams(location.search);
        const pid = params.get('pid');
        if (pid) {
            setHighlightedPartnerId(parseInt(pid));
        }
    }, [location.search]);

    useEffect(() => {
        fetch('https://localhost:7297/Partner/GetAll')
            .then(response => {
                if (!response.ok) {
                    throw new Error('Network response was not ok');
                }
                return response.json();
            })
            .then(data => setPartners(data))
            .catch(error => console.error('Error fetching data:', error));
    }, []);

    const fetchPolicies = (id) => {
        fetch(`https://localhost:7297/policies/by-partner/${id}`)
            .then(response => {
                if (!response.ok) {
                    throw new Error('Network response was not ok for policies');
                }
                return response.json();
            })
            .then(policiesData => {
                setSelectedPolicies(policiesData);
            })
            .catch(error => {
                console.error('Error fetching policies:', error);
                setSelectedPolicies([]); // Set to empty array on error
            });
    };

    const handleRowClick = (id) => {
        // Reset previous selections
        setSelectedPartner(null);
        setSelectedPolicies(null);

        // Fetch partner details
        fetch(`https://localhost:7297/Partner/${id}`)
            .then(response => {
                if (!response.ok) {
                    throw new Error('Network response was not ok for partner details');
                }
                return response.json();
            })
            .then(partnerData => {
                setSelectedPartner(partnerData);
                setShowModal(true);
                fetchPolicies(partnerData.id);
            })
            .catch(error => console.error('Error fetching partner details:', error));
    };

    const handleCloseModal = () => {
        setShowModal(false);
        setSelectedPartner(null);
        setSelectedPolicies(null);
    };

    const handleOpenAddPolicyModal = (e, partnerId, partnerName) => {
        e.stopPropagation(); // Stop event from bubbling up to the row
        setPolicyPartnerId(partnerId);
        setPolicyPartnerName(partnerName);
        setShowAddPolicyModal(true);
    };

    const handleCloseAddPolicyModal = () => {
        setShowAddPolicyModal(false);
        setPolicyPartnerId(null);
        setPolicyPartnerName('');
        setNewPolicy({ policyNumber: '', policyAmount: '' });
        setPolicyErrors({ policyNumber: '', policyAmount: '' });
        setNotification({ show: false, message: '', variant: '' });
    };

    const handlePolicySave = () => {
        const { policyNumber, policyAmount } = newPolicy;
        const newErrors = { policyNumber: '', policyAmount: '' };
        let isValid = true;

        // Policy Number validation
        if (!policyNumber) {
            newErrors.policyNumber = 'Policy Number is required.';
            isValid = false;
        } else if (!/^[a-zA-Z0-9]+$/.test(policyNumber)) {
            newErrors.policyNumber = 'Policy Number must be alphanumeric.';
            isValid = false;
        } else if (policyNumber.length < 10 || policyNumber.length > 15) {
            newErrors.policyNumber = 'Policy Number must be between 10 and 15 characters.';
            isValid = false;
        }

        // Policy Amount validation
        if (!policyAmount) {
            newErrors.policyAmount = 'Policy Amount is required.';
            isValid = false;
        } else if (!/^[0-9]+(\.[0-9]{1,2})?$/.test(policyAmount)) {
            newErrors.policyAmount = 'Policy Amount must be a valid decimal value (e.g., 10.50).';
            isValid = false;
        }

        setPolicyErrors(newErrors);

        if (isValid) {
            setIsSaving(true);
            const policyData = {
                partnerId: policyPartnerId,
                policyNumber: newPolicy.policyNumber,
                policyAmount: parseFloat(newPolicy.policyAmount)
            };

            fetch('https://localhost:7297/policies', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                },
                body: JSON.stringify(policyData),
            })
            .then(response => {
                if (response.status === 201) {
                    setNotification({ show: true, message: 'New policy succesfully saved', variant: 'success' });
                    setTimeout(() => {
                        handleCloseAddPolicyModal();
                        setIsSaving(false);
                    }, 3000);
                } else {
                    // Handle other statuses or errors
                    response.json().then(errorData => {
                        setNotification({ show: true, message: `Error: ${errorData.message || 'Could not save policy.'}`, variant: 'danger' });
                        setIsSaving(false);
                    });
                }
            })
            .catch(error => {
                console.error('Error saving policy:', error);
                setNotification({ show: true, message: 'Error saving policy.', variant: 'danger' });
                setIsSaving(false);
            });
        }
    };

    const handlePolicyInputChange = (e) => {
        const { name, value } = e.target;
        setNewPolicy(prev => ({ ...prev, [name]: value }));
    };


    // A helper function to format dates
    const formatDateTime = (dateString) => {
        if (!dateString) return ''; 

        // Again, replace space with 'T' for robust parsing
        const date = new Date(dateString.replace(' ', 'T'));

        // Function to add a leading zero to numbers less than 10
        const padTo2Digits = (num) => num.toString().padStart(2, '0');

        const day = padTo2Digits(date.getDate());
        const month = padTo2Digits(date.getMonth() + 1); // Month is 0-indexed, so we add 1
        const year = date.getFullYear();
        const hours = padTo2Digits(date.getHours());
        const minutes = padTo2Digits(date.getMinutes());
        const seconds = padTo2Digits(date.getSeconds());

        return `${day}.${month}.${year} ${hours}:${minutes}:${seconds}`;
    };


    /* A helper function to format gender */
    const getGenderDisplay = (genderCode) => {
        if (genderCode === 'M') {
            return 'Male';
        }
        if (genderCode === 'F') {
            return 'Female';
        }
        return '-'; // A default value
    };

    const formatCurrency = (amount) => {
        const number = parseFloat(amount);
        if (isNaN(number)) {
            return 'N/A';
        }
        return number.toFixed(2);
    };

    const getCounterColor = (length) => {
      if (length >= 10 && length <= 15) {
        return 'green';
      }
      return 'red';
    };


    return (
        <Container className="mt-4">
            <h1>All Partners</h1>
            <div style={{ width: '100%', display: 'flex', justifyContent: 'flex-end', marginBottom: '1rem' }}>
                                <Link to="/partner-add" className="btn btn-primary d-flex align-items-center" style={{ width: 'fit-content' }}>
                    <img src="add_partner.png" alt="Add Partner" style={{ width: '40px', height: '40px', marginRight: '8px' }} />
                    Add Partner
                </Link>
            </div>
            <Table striped bordered hover responsive className="mt-4">
                <thead>
                    <tr>
                        <th>ID</th>
                        <th>Full Name</th>
                        <th>Partner Number</th>
                        <th>Croatian PIN</th>
                        <th>Foreign</th>
                        <th>Gender</th>
                        <th>Created At</th>
                        <th></th>
                    </tr>
                </thead>
                <tbody>
                    {partners.length > 0 ? (
                        partners.map(partner => (
                            <tr key={partner.id}
                                className={partner.id === highlightedPartnerId ? 'table-primary' : ''}
                                onClick={() => handleRowClick(partner.id)}
                                style={{ cursor: 'pointer' }}>
                                <td>{partner.id}</td>
                                <td> {(partner.policyCount > 5 || partner.policyTotalAmount > 5000) && <span style={{ color: 'red' }}>* </span>} {partner.fullName}</td>
                                <td>{partner.partnerNumber}</td>
                                <td>{partner.croatianPIN || 'N/A'}</td>
                                <td>{partner.isForeign ? 'Yes' : 'No'}</td>
                                <td>{getGenderDisplay(partner.gender)}</td>
                                <td>{new Date(partner.createdAtUtc).toISOString().slice(0, 10).split('-').reverse().join('.')}</td>
                                <td><Button variant="primary" size="sm" onClick={(e) => handleOpenAddPolicyModal(e, partner.id, partner.fullName)}>New policy</Button></td>
                            </tr>
                        ))
                    ) : (
                        <tr>
                            <td colSpan="8" className="text-center">No partners found or API is not available.</td>
                        </tr>
                    )}
                </tbody>
            </Table>

            {selectedPartner && (
                <Modal show={showModal} onHide={handleCloseModal}>
                    <Modal.Header closeButton>
                        <Modal.Title>Partner Details</Modal.Title>
                    </Modal.Header>
                    <Modal.Body>
                        <Table striped bordered hover size="sm">
                            <tbody>
                                <tr>
                                    <td><strong>ID</strong></td>
                                    <td>{selectedPartner.id}</td>
                                </tr>
                                <tr>
                                    <td><strong>Full Name</strong></td>
                                    <td>{selectedPartner.fullName}</td>
                                </tr>
                                <tr>
                                    <td><strong>Address</strong></td>
                                    <td>{selectedPartner.address}</td>
                                </tr>
                                <tr>
                                    <td><strong>Partner Number</strong></td>
                                    <td>{selectedPartner.partnerNumber}</td>
                                </tr>
                                <tr>
                                    <td><strong>Croatian PIN</strong></td>
                                    <td>{selectedPartner.croatianPIN}</td>
                                </tr>
                                <tr>
                                    <td><strong>Partner Type ID</strong></td>
                                    <td>{selectedPartner.partnerTypeId}</td>
                               </tr>
                                <tr>
                                    <td><strong>Created At (UTC)</strong></td>
                                    <td>{formatDateTime(selectedPartner.createdAtUtc)}</td>
                                </tr>
                                <tr>
                                    <td><strong>Created By</strong></td>
                                    <td>{selectedPartner.createByUser}</td>
                                </tr>
                                <tr>
                                    <td><strong>Is Foreign</strong></td>
                                    <td>{selectedPartner.isForeign ? 'Yes' : 'No'}</td>
                                </tr>
                                <tr>
                                    <td><strong>External Code</strong></td>
                                    <td>{selectedPartner.externalCode}</td>
                                </tr>
                                <tr>
                                    <td><strong>Gender</strong></td>
                                    <td>{selectedPartner.gender === 'M' ? 'Male' : 'Female'}</td>
                                </tr>
                            </tbody>
                        </Table>

                        <h5 className="mt-4">Policies</h5>
                        {selectedPolicies ? (
                            selectedPolicies.length > 0 ? (
                                <Table striped bordered hover size="sm">
                                    <thead>
                                        <tr>
                                            <th>#</th>
                                            <th>Policy Number</th>
                                            <th>Policy Amount</th>
                                        </tr>
                                    </thead>
                                    <tbody>
                                        {selectedPolicies.map((policy, index) => (
                                            <tr key={policy.policyNumber}>
                                                <td>{index + 1}</td>
                                                <td>{policy.policyNumber}</td>
                                                <td>{formatCurrency(policy.policyAmount)}</td>
                                            </tr>
                                        ))}
                                    </tbody>
                                </Table>
                            ) : (
                                <p>No policies found for this partner.</p>
                            )
                        ) : (
                            <p>Loading policies...</p>
                        )}
                    </Modal.Body>
                    <Modal.Footer>
                        <Button variant="secondary" onClick={handleCloseModal}>
                            Close
                        </Button>
                    </Modal.Footer>
                </Modal>
            )}

            {/* Modal for adding a new policy */}
            <Modal show={showAddPolicyModal} onHide={handleCloseAddPolicyModal} centered>
                <Modal.Header closeButton>
                    <Modal.Title>Add New Policy</Modal.Title>
                </Modal.Header>
                <Modal.Body>
                    {notification.show && <Alert variant={notification.variant}>{notification.message}</Alert>}
                    <p>Adding a new policy for Partner: <strong>{policyPartnerName}</strong></p>
                    <Form noValidate>
                        <Form.Group className="mb-3">
                            <Form.Label>Policy Number</Form.Label>
                            <Form.Control
                                type="text"
                                name="policyNumber"
                                placeholder="More then 10 or less the 15 characters"
                                value={newPolicy.policyNumber}
                                onChange={handlePolicyInputChange}
                                isInvalid={!!policyErrors.policyNumber}
                                disabled={isSaving}
                            />
                            <Form.Text style={{ color: getCounterColor(newPolicy.policyNumber.length) }}>
                                {newPolicy.policyNumber.length} characters
                            </Form.Text>
                            <Form.Control.Feedback type="invalid">
                                {policyErrors.policyNumber}
                            </Form.Control.Feedback>
                        </Form.Group>
                        <Form.Group className="mb-3">
                            <Form.Label>Policy Amount</Form.Label>
                            <Form.Control
                                type="text"
                                name="policyAmount"
                                value={newPolicy.policyAmount}
                                onChange={handlePolicyInputChange}
                                isInvalid={!!policyErrors.policyAmount}
                                disabled={isSaving}
                            />
                            <Form.Control.Feedback type="invalid">
                                {policyErrors.policyAmount}
                            </Form.Control.Feedback>
                        </Form.Group>
                    </Form>
                </Modal.Body>
                <Modal.Footer>
                    <Button variant="secondary" onClick={handleCloseAddPolicyModal} disabled={isSaving}>
                        Close
                    </Button>
                    <Button variant="primary" onClick={handlePolicySave} disabled={isSaving}>
                        {isSaving ? 'Saving...' : 'Save Policy'}
                    </Button>
                </Modal.Footer>
            </Modal>
        </Container>
    );
}

export default PartnerAll;