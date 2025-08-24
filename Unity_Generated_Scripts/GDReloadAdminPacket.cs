// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDReloadAdminPacket : IMessage<GDReloadAdminPacket>
    {
        private static readonly MessageParser<GDReloadAdminPacket> _parser = new MessageParser<GDReloadAdminPacket>(() => new GDReloadAdminPacket());
        
        public static MessageParser<GDReloadAdminPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDReloadAdminPacket() { OnConstruction(); }

        partial void OnConstruction();

        private Google.Protobuf.ByteString ip_;
        public Google.Protobuf.ByteString Ip
        {
            get { return ip_; }
            set { ip_ = value; }
        }

        public GDReloadAdminPacket Clone() { return new GDReloadAdminPacket(this); }

        public GDReloadAdminPacket(GDReloadAdminPacket other) : this()
        {
            ip_ = other.ip_;
        }

        public override bool Equals(object other) { return Equals(other as GDReloadAdminPacket); }
        
        public bool Equals(GDReloadAdminPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDReloadAdminPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
