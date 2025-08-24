// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class DGAddBlockCountryIPPacket : IMessage<DGAddBlockCountryIPPacket>
    {
        private static readonly MessageParser<DGAddBlockCountryIPPacket> _parser = new MessageParser<DGAddBlockCountryIPPacket>(() => new DGAddBlockCountryIPPacket());
        
        public static MessageParser<DGAddBlockCountryIPPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public DGAddBlockCountryIPPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint ip_from_;
        public uint IpFrom
        {
            get { return ip_from_; }
            set { ip_from_ = value; }
        }

        private uint ip_to_;
        public uint IpTo
        {
            get { return ip_to_; }
            set { ip_to_ = value; }
        }

        public DGAddBlockCountryIPPacket Clone() { return new DGAddBlockCountryIPPacket(this); }

        public DGAddBlockCountryIPPacket(DGAddBlockCountryIPPacket other) : this()
        {
            ip_from_ = other.ip_from_;
            ip_to_ = other.ip_to_;
        }

        public override bool Equals(object other) { return Equals(other as DGAddBlockCountryIPPacket); }
        
        public bool Equals(DGAddBlockCountryIPPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(DGAddBlockCountryIPPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
