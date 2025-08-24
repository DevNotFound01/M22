// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class DGMaintenancePacket : IMessage<DGMaintenancePacket>
    {
        private static readonly MessageParser<DGMaintenancePacket> _parser = new MessageParser<DGMaintenancePacket>(() => new DGMaintenancePacket());
        
        public static MessageParser<DGMaintenancePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public DGMaintenancePacket() { OnConstruction(); }

        partial void OnConstruction();

        private int shutdown_timer_;
        public int ShutdownTimer
        {
            get { return shutdown_timer_; }
            set { shutdown_timer_ = value; }
        }

        private bool maintenance_;
        public bool Maintenance
        {
            get { return maintenance_; }
            set { maintenance_ = value; }
        }

        private int maintenance_duration_;
        public int MaintenanceDuration
        {
            get { return maintenance_duration_; }
            set { maintenance_duration_ = value; }
        }

        public DGMaintenancePacket Clone() { return new DGMaintenancePacket(this); }

        public DGMaintenancePacket(DGMaintenancePacket other) : this()
        {
            shutdown_timer_ = other.shutdown_timer_;
            maintenance_ = other.maintenance_;
            maintenance_duration_ = other.maintenance_duration_;
        }

        public override bool Equals(object other) { return Equals(other as DGMaintenancePacket); }
        
        public bool Equals(DGMaintenancePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(DGMaintenancePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
