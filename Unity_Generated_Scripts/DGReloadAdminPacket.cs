// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class DGReloadAdminPacket : IMessage<DGReloadAdminPacket>
    {
        private static readonly MessageParser<DGReloadAdminPacket> _parser = new MessageParser<DGReloadAdminPacket>(() => new DGReloadAdminPacket());
        
        public static MessageParser<DGReloadAdminPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public DGReloadAdminPacket() { OnConstruction(); }

        partial void OnConstruction();

        private readonly Google.Protobuf.Collections.RepeatedField<TAdminInfo> admins_ = new Google.Protobuf.Collections.RepeatedField<TAdminInfo>();
        public Google.Protobuf.Collections.RepeatedField<TAdminInfo> Admins { get { return admins_; } }

        private readonly Google.Protobuf.Collections.RepeatedField<uint> admin_configs_ = new Google.Protobuf.Collections.RepeatedField<uint>();
        public Google.Protobuf.Collections.RepeatedField<uint> AdminConfigs { get { return admin_configs_; } }

        public DGReloadAdminPacket Clone() { return new DGReloadAdminPacket(this); }

        public DGReloadAdminPacket(DGReloadAdminPacket other) : this()
        {
            admins_.Add(other.admins_);
            admin_configs_.Add(other.admin_configs_);
        }

        public override bool Equals(object other) { return Equals(other as DGReloadAdminPacket); }
        
        public bool Equals(DGReloadAdminPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(DGReloadAdminPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
