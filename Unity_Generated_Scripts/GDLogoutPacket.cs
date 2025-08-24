// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDLogoutPacket : IMessage<GDLogoutPacket>
    {
        private static readonly MessageParser<GDLogoutPacket> _parser = new MessageParser<GDLogoutPacket>(() => new GDLogoutPacket());
        
        public static MessageParser<GDLogoutPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDLogoutPacket() { OnConstruction(); }

        partial void OnConstruction();

        private Google.Protobuf.ByteString login_;
        public Google.Protobuf.ByteString Login
        {
            get { return login_; }
            set { login_ = value; }
        }

        private Google.Protobuf.ByteString passwd_;
        public Google.Protobuf.ByteString Passwd
        {
            get { return passwd_; }
            set { passwd_ = value; }
        }

        public GDLogoutPacket Clone() { return new GDLogoutPacket(this); }

        public GDLogoutPacket(GDLogoutPacket other) : this()
        {
            login_ = other.login_;
            passwd_ = other.passwd_;
        }

        public override bool Equals(object other) { return Equals(other as GDLogoutPacket); }
        
        public bool Equals(GDLogoutPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDLogoutPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
